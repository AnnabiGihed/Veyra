namespace Veyra.ApiService.Tests.Features.Supplements;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Supplements;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies supplement tracking against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class SupplementTests(PostgresServer server)
{
	#region Item Tests
	/// <summary>
	/// Verifies items, doses, versions, ownership, archiving and the export.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Supplements_AreTrackedAndPrivate()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "supplements");
		await client.EnableAsync("Supplements");
		await other.EnableAsync("Supplements");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Supplement.Invalid", HttpMethod.Post, "supplements", Item(new string('a', 81)));

		var item = await client.PostAsync<SupplementView>("supplements", Item(" 1 drop "));
		var change = new { item = Item("2 drops"), expectedVersion = item.Version };
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Supplement.NotFound", HttpMethod.Put, $"supplements/{item.Id}", change);
		var dose = $"supplements/{item.Id}/doses/2027-01-04/08:00:00";
		using var taken = await client.SendAsync(HttpMethod.Put, dose, new { status = "Taken" });
		using var skipped = await client.SendAsync(HttpMethod.Put, dose, new { status = "Skipped" });

		Assert.Equal(" 1 drop ", item.DoseText);
		Assert.Equal(HttpStatusCode.NoContent, skipped.StatusCode);
		Assert.Equal(DoseStatus.Skipped, Assert.Single(await client.GetAsync<List<PlannedDoseView>>("supplements/days/2027-01-04")).Status);
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Supplement.Dose.NotPlanned", HttpMethod.Put, $"supplements/{item.Id}/doses/2027-01-05/08:00:00", new { status = "Taken" });
		await client.SendAsync<SupplementView>(HttpMethod.Put, $"supplements/{item.Id}", change);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Supplement.VersionMismatch", HttpMethod.Put, $"supplements/{item.Id}", change);
		using var archived = await client.SendAsync(HttpMethod.Delete, $"supplements/{item.Id}");
		Assert.Empty(await client.GetAsync<List<SupplementView>>("supplements"));
		var export = await client.GetAsync<AccountExport>("account/export");
		Assert.Equal(1, ((JsonElement)export.Sections["supplements"]).GetProperty("items")[0].GetProperty("doses").GetArrayLength());
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds an item taken on Mondays.
	/// </summary>
	/// <param name="doseText">The dose.</param>
	/// <returns>The body.</returns>
	private static object Item(string doseText) => new
	{
		name = "Vitamin D",
		kind = "Supplement",
		origin = "SelfChosen",
		doseText,
		weekdays = new[] { "Monday" },
		times = new[] { "08:00:00" },
		remindersEnabled = false,
	};
	#endregion
}
