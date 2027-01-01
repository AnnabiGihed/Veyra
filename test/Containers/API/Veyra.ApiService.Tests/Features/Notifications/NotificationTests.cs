namespace Veyra.ApiService.Tests.Features.Notifications;

using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Veyra.ApiService.Tests.Features.Today;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Notifications.Settings;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies reminder settings and push tokens over the API on PostgreSQL.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class NotificationTests(PostgresServer server)
{
	#region Settings Tests
	/// <summary>
	/// Verifies the defaults, the limits and the version check of the settings.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Settings_AreChecked()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		var initial = await client.GetAsync<NotificationSettingsView>("notifications/settings");

		Assert.Equal((0, 8), (initial.Version, initial.DailyBudget));
		Assert.Equal(Enum.GetValues<ReminderCategory>().Length, initial.Categories.Count);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, "notifications/settings", DayApi.Settings(0, 21));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, "notifications/settings", new { expectedVersion = 0 });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Notifications.Settings.Invalid", HttpMethod.Put, "notifications/settings", DayApi.Settings(0, 5, "22:00:00"));
		var saved = await client.SendAsync<NotificationSettingsView>(HttpMethod.Put, "notifications/settings", DayApi.Settings(0, 5, disabled: "Meal"));
		Assert.False(saved.Categories.Single(choice => choice.Category == ReminderCategory.Meal).IsEnabled);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Notifications.Settings.VersionMismatch", HttpMethod.Put, "notifications/settings", DayApi.Settings(0));
	}
	#endregion

	#region Push Token Tests
	/// <summary>
	/// Verifies that a token is kept per device, exported without its value, private and forgotten at sign-out.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task PushToken_IsKeptPrivateAndForgotten()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		var token = $"token-{Guid.NewGuid():N}";
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, "devices/current/push-token", new { token = new string('t', 4097) });

		await PutTokenAsync(client, token);
		await PutTokenAsync(client, token);

		var export = JsonSerializer.Serialize(await client.GetAsync<AccountExport>("account/export"), ApiClient.Json);
		Assert.DoesNotContain(token, export, StringComparison.Ordinal);
		Assert.Equal(1, DeviceCount(await client.GetAsync<AccountExport>("account/export")));
		Assert.Equal(0, DeviceCount(await other.GetAsync<AccountExport>("account/export")));

		using var removed = await client.SendAsync(HttpMethod.Delete, "devices/current/push-token");
		Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
		Assert.Equal(0, DeviceCount(await client.GetAsync<AccountExport>("account/export")));

		await PutTokenAsync(client, token);
		using var signedOut = await client.SendAsync(HttpMethod.Delete, "sessions/current");
		Assert.Equal(HttpStatusCode.NoContent, signedOut.StatusCode);
		var context = server.CreateContext();
		await using (context)
		{
			Assert.False(await context.Set<PushDevice>().AnyAsync(device => device.Token == token));
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Registers a token and expects success.
	/// </summary>
	/// <param name="client">The device.</param>
	/// <param name="token">The token.</param>
	/// <returns>A task that completes when the push token is registered.</returns>
	private static async Task PutTokenAsync(ApiClient client, string token)
	{
		using var response = await client.SendAsync(HttpMethod.Put, "devices/current/push-token", new { token }).ConfigureAwait(false);
		Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
	}

	/// <summary>
	/// Counts the exported devices.
	/// </summary>
	/// <param name="export">The export.</param>
	/// <returns>The count.</returns>
	private static int DeviceCount(AccountExport export) =>
		((JsonElement)export.Sections["notifications"]).GetProperty("devices").GetArrayLength();
	#endregion
}
