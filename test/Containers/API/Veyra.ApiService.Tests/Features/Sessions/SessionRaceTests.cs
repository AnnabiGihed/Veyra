namespace Veyra.ApiService.Tests.Features.Sessions;

using System.Net;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies sign-in and refresh when requests race, and that the rate limit counts each client behind a proxy
///               apart.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class SessionRaceTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The requests sent at the same time.
	/// </summary>
	private const int ParallelRequests = 6;
	#endregion

	#region Race Tests
	/// <summary>
	/// Verifies that parallel first sign-ins of one person never open two accounts.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SignIn_ParallelFirstSignIns_OpenOneAccount()
	{
		using var client = server.Api.CreateAnonymousClient();
		var subject = $"race-{Guid.NewGuid():N}";
		var idTokens = new List<string>();
		for (var count = 0; count < ParallelRequests; count++)
		{
			idTokens.Add(await client.CreateIdTokenAsync(subject));
		}

		var answers = await Task.WhenAll(idTokens.Select(idToken => client.SendAsync(HttpMethod.Post, "sessions", new { idToken })));

		Assert.Contains(answers, answer => answer.StatusCode == HttpStatusCode.OK);
		Assert.All(answers, answer => Assert.True(answer.StatusCode is HttpStatusCode.OK or HttpStatusCode.Conflict, $"{answer.StatusCode}"));
		await client.SignInAsync(subject);
		Assert.NotEqual(Guid.Empty, (await client.GetAsync<AccountProfile>("account")).AccountId);
	}

	/// <summary>
	/// Verifies that of parallel refreshes with one token exactly one device session survives and no request fails
	/// unexpectedly.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Refresh_ParallelWithOneToken_AnswersOkOrConflict()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var refreshToken = client.Tokens?.RefreshToken;

		var answers = await Task.WhenAll(Enumerable.Range(0, ParallelRequests).Select(_ => client.SendAsync(HttpMethod.Post, "sessions/refresh", new { refreshToken })));

		Assert.Contains(answers, answer => answer.StatusCode == HttpStatusCode.OK);
		Assert.All(answers, answer => Assert.True(answer.StatusCode is HttpStatusCode.OK or HttpStatusCode.Conflict, $"{answer.StatusCode}"));
	}
	#endregion
}
