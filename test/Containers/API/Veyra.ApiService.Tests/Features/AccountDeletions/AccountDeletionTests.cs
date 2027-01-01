namespace Veyra.ApiService.Tests.Features.AccountDeletions;

using System.Net;
using Microsoft.EntityFrameworkCore;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the deletion that a Google sign-in proves without a session (ADR-0020), against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class AccountDeletionTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The path of the deletion.
	/// </summary>
	private const string Deletions = "account-deletions";

	/// <summary>
	/// The path that issues a challenge for a deletion.
	/// </summary>
	private const string DeletionChallenges = "account-deletions/challenges";

	/// <summary>
	/// The code of every refusal.
	/// </summary>
	private const string Refused = "Account.SignIn.Refused";
	#endregion

	#region Deletion Tests
	/// <summary>
	/// Verifies that the account and its sessions are gone, one recovery record is kept and the old access token is refused.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithAccount_RemovesAccountAndSessionsAndRecordsOnce()
	{
		using var phone = server.Api.CreateAnonymousClient();
		var subject = NewSubject();
		await phone.SignInAsync(subject);
		var account = (await phone.GetAsync<AccountProfile>("account")).AccountId;
		using var visitor = server.Api.CreateAnonymousClient();
		var idToken = await CreateDeletionTokenAsync(visitor, subject);

		using var response = await visitor.SendAsync(HttpMethod.Post, Deletions, new { idToken });

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		Assert.True(response.Headers.CacheControl?.NoStore);
		Assert.Equal(0, await CountAccountsAsync(subject));
		Assert.Equal(0, await CountSessionsAsync(account));
		Assert.Equal(1, await CountErasuresAsync(account));
		await phone.AssertFailsAsync(HttpStatusCode.Unauthorized, code: null, HttpMethod.Get, "account");
	}

	/// <summary>
	/// Verifies that a person without an account gets the same answer, and that nothing is created or recorded.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithoutAccount_AnswersTheSameAndStoresNothing()
	{
		using var visitor = server.Api.CreateAnonymousClient();
		var subject = NewSubject();
		var idToken = await CreateDeletionTokenAsync(visitor, subject);
		var erasuresBefore = await CountErasuresAsync(account: null);

		using var response = await visitor.SendAsync(HttpMethod.Post, Deletions, new { idToken });

		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
		Assert.Equal(0, await CountAccountsAsync(subject));
		Assert.Equal(erasuresBefore, await CountErasuresAsync(account: null));
	}

	/// <summary>
	/// Verifies that two deletions of one account at the same time leave one recovery record and no server error.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_TwiceAtOnce_RecordsOnceWithoutServerError()
	{
		using var phone = server.Api.CreateAnonymousClient();
		var subject = NewSubject();
		await phone.SignInAsync(subject);
		var account = (await phone.GetAsync<AccountProfile>("account")).AccountId;
		using var first = server.Api.CreateAnonymousClient();
		using var second = server.Api.CreateAnonymousClient();
		var firstToken = await CreateDeletionTokenAsync(first, subject);
		var secondToken = await CreateDeletionTokenAsync(second, subject);

		var responses = await Task.WhenAll(
			first.SendAsync(HttpMethod.Post, Deletions, new { idToken = firstToken }),
			second.SendAsync(HttpMethod.Post, Deletions, new { idToken = secondToken }));

		var statuses = responses.Select(response => response.StatusCode).ToArray();
		Array.ForEach(responses, response => response.Dispose());
		Assert.Contains(HttpStatusCode.NoContent, statuses);
		Assert.All(statuses, status => Assert.True(status is HttpStatusCode.NoContent or HttpStatusCode.Conflict, $"Answered {status}."));
		Assert.Equal(0, await CountAccountsAsync(subject));
		Assert.Equal(1, await CountErasuresAsync(account));
	}
	#endregion

	#region Refusal Tests
	/// <summary>
	/// Verifies that a token works once, so that a repeated request cannot delete a new account of the same person.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithReplayedToken_IsRefused()
	{
		using var visitor = server.Api.CreateAnonymousClient();
		var subject = NewSubject();
		var idToken = await CreateDeletionTokenAsync(visitor, subject);
		using var first = await visitor.SendAsync(HttpMethod.Post, Deletions, new { idToken });
		using var phone = server.Api.CreateAnonymousClient();
		await phone.SignInAsync(subject);

		await visitor.AssertFailsAsync(HttpStatusCode.Unauthorized, Refused, HttpMethod.Post, Deletions, new { idToken });

		Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
		Assert.Equal(1, await CountAccountsAsync(subject));
	}

	/// <summary>
	/// Verifies that an expired challenge deletes nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithExpiredChallenge_IsRefused()
	{
		var clock = new TestClock();
		await using var api = server.CreateApi(clock);
		using var phone = api.CreateAnonymousClient();
		var subject = NewSubject();
		await phone.SignInAsync(subject);
		var challenge = await phone.PostAsync<SignInChallenge>(DeletionChallenges, body: null);
		var idToken = api.Google.CreateIdToken(subject, challenge.Nonce, TestGoogleIssuer.StaffAudience);
		clock.Now = challenge.ExpiresAtUtc.AddSeconds(1);

		using var visitor = api.CreateAnonymousClient();
		await visitor.AssertFailsAsync(HttpStatusCode.Unauthorized, Refused, HttpMethod.Post, Deletions, new { idToken });

		Assert.Equal(1, await CountAccountsAsync(subject));
	}

	/// <summary>
	/// Verifies that a challenge of a sign-in cannot delete, and stays usable for its sign-in.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithSignInChallenge_IsRefused()
	{
		using var client = server.Api.CreateAnonymousClient();
		var subject = ApiFactory.StaffSubject;
		var idToken = await client.CreateIdTokenAsync(subject, TestGoogleIssuer.StaffAudience);

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, Refused, HttpMethod.Post, Deletions, new { idToken });

		await client.PostAsync<SessionTokens>("sessions", new { idToken });
	}

	/// <summary>
	/// Verifies that a deletion challenge cannot start a session.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_WithDeletionToken_IsRefused()
	{
		using var visitor = server.Api.CreateAnonymousClient();
		var subject = NewSubject();
		var idToken = await CreateDeletionTokenAsync(visitor, subject, TestGoogleIssuer.Audience);

		await visitor.AssertFailsAsync(HttpStatusCode.Unauthorized, Refused, HttpMethod.Post, "sessions", new { idToken });

		Assert.Equal(0, await CountAccountsAsync(subject));
	}

	/// <summary>
	/// Verifies that only the web client proves a deletion: a token of the phone app is refused.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithPhoneClientToken_IsRefused()
	{
		using var phone = server.Api.CreateAnonymousClient();
		var subject = NewSubject();
		await phone.SignInAsync(subject);
		var idToken = await CreateDeletionTokenAsync(phone, subject, TestGoogleIssuer.Audience);

		await phone.AssertFailsAsync(HttpStatusCode.Unauthorized, Refused, HttpMethod.Post, Deletions, new { idToken });

		Assert.Equal(1, await CountAccountsAsync(subject));
	}

	/// <summary>
	/// Verifies that a missing or oversized token is refused before it is read.
	/// </summary>
	/// <param name="length">The length of the token.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(0)]
	[InlineData(8193)]
	public async Task Delete_WithTokenOfAWrongLength_IsInvalid(int length)
	{
		using var visitor = server.Api.CreateAnonymousClient();

		await visitor.AssertFailsAsync(HttpStatusCode.BadRequest, code: null, HttpMethod.Post, Deletions, new { idToken = new string('a', length) });
	}

	/// <summary>
	/// Verifies that deletions and sign-ins of one address are counted apart, so that neither can stop the other.
	/// </summary>
	/// <param name="exhausted">The operation that is used up.</param>
	/// <param name="other">The operation that stays open.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(DeletionChallenges, "sessions/challenges")]
	[InlineData("sessions/challenges", DeletionChallenges)]
	public async Task Limits_OfDeletionAndSignIn_AreCountedApart(string exhausted, string other)
	{
		await using var api = server.CreateApi(new Dictionary<string, string?>(StringComparer.Ordinal) { ["RateLimits:SignInPermits"] = "1" });
		using var visitor = api.CreateAnonymousClient();
		using var first = await visitor.SendAsync(HttpMethod.Post, exhausted);
		using var limited = await visitor.SendAsync(HttpMethod.Post, exhausted);

		using var open = await visitor.SendAsync(HttpMethod.Post, other);

		Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
		Assert.Equal(HttpStatusCode.OK, open.StatusCode);
	}

	/// <summary>
	/// Verifies that both operations count against the deletion limit of the address.
	/// </summary>
	/// <param name="path">The operation.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(DeletionChallenges)]
	[InlineData(Deletions)]
	public async Task Deletions_OverTheDeletionLimit_AreRefused(string path)
	{
		await using var api = server.CreateApi(new Dictionary<string, string?>(StringComparer.Ordinal) { ["RateLimits:SignInPermits"] = "1" });
		using var visitor = api.CreateAnonymousClient();
		using var first = await visitor.SendAsync(HttpMethod.Post, path, new { idToken = "not-a-token" });

		using var second = await visitor.SendAsync(HttpMethod.Post, path, new { idToken = "not-a-token" });

		Assert.NotEqual(HttpStatusCode.TooManyRequests, first.StatusCode);
		Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Names a person that no other test knows.
	/// </summary>
	/// <returns>The subject.</returns>
	private static string NewSubject() => $"leaving-{Guid.NewGuid():N}";

	/// <summary>
	/// Asks for a deletion challenge and answers it with an ID token.
	/// </summary>
	/// <param name="client">The caller.</param>
	/// <param name="subject">The person.</param>
	/// <param name="audience">The client that asks Google.</param>
	/// <returns>The ID token.</returns>
	private async Task<string> CreateDeletionTokenAsync(ApiClient client, string subject, string audience = TestGoogleIssuer.StaffAudience)
	{
		var challenge = await client.PostAsync<SignInChallenge>(DeletionChallenges, body: null).ConfigureAwait(false);
		return server.Api.Google.CreateIdToken(subject, challenge.Nonce, audience);
	}

	/// <summary>
	/// Counts the accounts of a subject.
	/// </summary>
	/// <param name="subject">The subject.</param>
	/// <returns>The number of accounts.</returns>
	private async Task<int> CountAccountsAsync(string subject)
	{
		var database = server.CreateContext();
		await using (database.ConfigureAwait(false))
		{
			return await database.Set<Account>().CountAsync(account => account.Subject == subject).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Counts the device sessions of an account.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <returns>The number of sessions.</returns>
	private async Task<int> CountSessionsAsync(Guid account)
	{
		var database = server.CreateContext();
		await using (database.ConfigureAwait(false))
		{
			var id = new AccountId(account);
			return await database.Set<DeviceSession>().CountAsync(session => EF.Property<AccountId>(session, "AccountId") == id).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Counts the recovery records.
	/// </summary>
	/// <param name="account">The account, or <see langword="null"/> for all of them.</param>
	/// <returns>The number of records.</returns>
	private async Task<int> CountErasuresAsync(Guid? account)
	{
		var database = server.CreateContext();
		await using (database.ConfigureAwait(false))
		{
			return await database.Set<ErasureRecord>().CountAsync(record => account == null || record.AccountId == account).ConfigureAwait(false);
		}
	}
	#endregion
}
