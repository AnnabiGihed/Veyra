namespace Veyra.ApiService.Tests.Features.Notifications;

using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Notifications.Events;
using Veyra.Application.Features.Operations.Cleanup;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies who holds a push token, when it is forgotten and who is hinted.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class PushDeviceLifecycleTests(PostgresServer server)
{
	#region Token Ownership Tests
	/// <summary>
	/// Verifies that a token registered by another account leaves the first one.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Register_TokenOfAnotherAccount_MovesIt()
	{
		using var first = await server.Api.CreateSignedInClientAsync();
		using var second = await server.Api.CreateSignedInClientAsync();
		var token = NewToken();

		await RegisterAsync(first, token);
		await RegisterAsync(second, token);

		var device = Assert.Single(await DevicesAsync(token));
		Assert.Equal(await AccountOfAsync(second), device.AccountId);
	}

	/// <summary>
	/// Verifies that two registrations of one token at once end in one row, the loser answered with a conflict.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Register_SameTokenInParallel_KeepsOne()
	{
		using var first = await server.Api.CreateSignedInClientAsync();
		using var second = await server.Api.CreateSignedInClientAsync();

		for (var round = 0; round < ParallelRounds; round++)
		{
			var token = NewToken();
			var answers = await Task.WhenAll(
				first.SendAsync(HttpMethod.Put, "devices/current/push-token", new { token }),
				second.SendAsync(HttpMethod.Put, "devices/current/push-token", new { token }));

			Assert.All(answers, answer => Assert.Contains(answer.StatusCode, new[] { HttpStatusCode.NoContent, HttpStatusCode.Conflict }));
			Assert.Single(await DevicesAsync(token));
			foreach (var answer in answers)
			{
				answer.Dispose();
			}
		}
	}
	#endregion

	#region Ended Session Tests
	/// <summary>
	/// Verifies that reusing a spent refresh token forgets the push token of the revoked device.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Refresh_ReusedToken_ForgetsDevice()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var token = NewToken();
		await RegisterAsync(client, token);
		var original = client.Tokens?.RefreshToken;
		client.Use(await client.PostAsync<SessionTokens>("sessions/refresh", new { refreshToken = original }));
		client.Use(await client.PostAsync<SessionTokens>("sessions/refresh", new { client.Tokens?.RefreshToken }));

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, null, HttpMethod.Post, "sessions/refresh", new { refreshToken = original });

		Assert.Empty(await DevicesAsync(token));
	}

	/// <summary>
	/// Verifies that the device evicted by one sign-in too many loses its push token.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task SignIn_TooManyDevices_ForgetsEvictedDevice()
	{
		using var oldest = await server.Api.CreateSignedInClientAsync();
		var token = NewToken();
		await RegisterAsync(oldest, token);

		for (var device = 0; device < Account.MaximumDevices; device++)
		{
			using var next = server.Api.CreateAnonymousClient();
			await next.SignInAsync(oldest.Subject);
		}

		Assert.Empty(await DevicesAsync(token));
	}

	/// <summary>
	/// Verifies that the retention run removes the device of an expired session.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Cleanup_ExpiredSession_RemovesDevice()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			var token = NewToken();
			await RegisterAsync(client, token);
			clock.Now = DateTimeOffset.UtcNow + Account.SlidingLifetime + TimeSpan.FromDays(1);

			await using var scope = api.Services.CreateAsyncScope();
			var result = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new RunRetentionCleanupCommand());

			Assert.True(result.IsSuccess);
			Assert.Empty(await DevicesAsync(token));
		}
	}
	#endregion

	#region Kept Session Tests
	/// <summary>
	/// Verifies that the retention run keeps the device of a live session, also after its token rotated.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Cleanup_RotatedLiveSession_KeepsDevice()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var token = NewToken();
		await RegisterAsync(client, token);
		client.Use(await client.PostAsync<SessionTokens>("sessions/refresh", new { client.Tokens?.RefreshToken }));
		await using var scope = server.Api.Services.CreateAsyncScope();

		var result = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new RunRetentionCleanupCommand());

		Assert.True(result.IsSuccess);
		Assert.Single(await DevicesAsync(token));
	}
	#endregion

	#region Sync Hint Tests
	/// <summary>
	/// Verifies that one event hints a live device once, however often it is delivered.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Dispatch_ReplayedEvent_HintsOnce()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await RegisterAsync(client, NewToken());
		var account = await AccountOfAsync(client);
		var eventId = Guid.CreateVersion7();

		await DispatchAsync(server.Api, eventId, account);
		await DispatchAsync(server.Api, eventId, account);

		Assert.Equal(1, await AttemptCountAsync(account));
	}

	/// <summary>
	/// Verifies that a device left over from a signed-out session gets no hint.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Dispatch_SignedOutSession_GetsNoHint()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var account = await AccountOfAsync(client);
		var token = NewToken();
		await RegisterAsync(client, token);
		var family = Assert.Single(await DevicesAsync(token)).SessionFamilyId;
		using var signedOut = await client.SendAsync(HttpMethod.Delete, "sessions/current");
		var context = server.CreateContext();
		await using (context)
		{
			context.Add(PushDevice.Register(account, family, token, DateTimeOffset.UtcNow).Value);
			await context.SaveChangesAsync();
		}

		await DispatchAsync(server.Api, Guid.CreateVersion7(), account);

		Assert.Equal(0, await AttemptCountAsync(account));
	}

	/// <summary>
	/// Verifies that a device whose session expired gets no hint.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Dispatch_ExpiredSession_GetsNoHint()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			var account = await AccountOfAsync(client);
			await RegisterAsync(client, NewToken());
			clock.Now = DateTimeOffset.UtcNow + Account.SlidingLifetime + TimeSpan.FromDays(1);

			await DispatchAsync(api, Guid.CreateVersion7(), account);

			Assert.Equal(0, await AttemptCountAsync(account));
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// The rounds of parallel registrations, so that at least some overlap.
	/// </summary>
	private const int ParallelRounds = 10;

	/// <summary>
	/// Makes a token no other test uses.
	/// </summary>
	/// <returns>The token.</returns>
	private static string NewToken() => $"token-{Guid.NewGuid():N}";

	/// <summary>
	/// Registers a token and expects success.
	/// </summary>
	/// <param name="client">The device.</param>
	/// <param name="token">The token.</param>
	/// <returns>A task that completes when the push token is registered.</returns>
	private static async Task RegisterAsync(ApiClient client, string token)
	{
		using var response = await client.SendAsync(HttpMethod.Put, "devices/current/push-token", new { token }).ConfigureAwait(false);
		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	/// <summary>
	/// Reads the account of a client.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <returns>The account.</returns>
	private static async Task<AccountId> AccountOfAsync(ApiClient client) =>
		new((await client.GetAsync<AccountProfile>("account").ConfigureAwait(false)).AccountId);

	/// <summary>
	/// Delivers one event to the dispatcher of a host.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <param name="eventId">The event.</param>
	/// <param name="account">The account.</param>
	/// <returns>A task that completes when the sync hint is dispatched.</returns>
	private static async Task DispatchAsync(ApiFactory api, Guid eventId, AccountId account)
	{
		var scope = api.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			await scope.ServiceProvider.GetRequiredService<SyncHintDispatcher>()
				.DispatchAsync(eventId, account, CancellationToken.None)
				.ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Reads the devices that hold a token.
	/// </summary>
	/// <param name="token">The token.</param>
	/// <returns>The devices.</returns>
	private async Task<List<PushDevice>> DevicesAsync(string token)
	{
		var context = server.CreateContext();
		await using (context.ConfigureAwait(false))
		{
			return await context.Set<PushDevice>().AsNoTracking().Where(device => device.Token == token).ToListAsync().ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Counts the attempts to reach the devices of an account.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <returns>The count.</returns>
	private async Task<int> AttemptCountAsync(AccountId account)
	{
		var context = server.CreateContext();
		await using (context.ConfigureAwait(false))
		{
			var devices = context.Set<PushDevice>().Where(device => device.AccountId == account);
			return await context.Set<PushAttempt>()
				.CountAsync(attempt => devices.Any(device => device.Id == attempt.DeviceId))
				.ConfigureAwait(false);
		}
	}
	#endregion
}
