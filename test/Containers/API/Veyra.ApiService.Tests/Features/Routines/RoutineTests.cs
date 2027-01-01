namespace Veyra.ApiService.Tests.Features.Routines;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the routine against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class RoutineTests(PostgresServer server)
{
	#region Routine Tests
	/// <summary>
	/// Verifies adding, ordering, changing and removing tasks with a dependency.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Routine_Changes_KeepDependenciesValid()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Routines");
		var shower = await PlanningApi.AddTaskAsync(client, "Shower");
		var dress = await client.PostAsync<RoutineTaskView>("routines/tasks", PlanningApi.Task("Dress", 10, shower.Id));

		var ordered = await client.SendAsync<List<RoutineTaskView>>(HttpMethod.Put, "routines/tasks/order", new { ids = new[] { dress.Id, shower.Id } });

		Assert.Equal([dress.Id, shower.Id], ordered.Select(task => task.Id));
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Routines.Task.HasDependents", HttpMethod.Delete, $"routines/tasks/{shower.Id}");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Routines.Task.DependencyCycle", HttpMethod.Put, $"routines/tasks/{shower.Id}", PlanningApi.Task("Shower", 15, dress.Id));
		using var removed = await client.SendAsync(HttpMethod.Delete, $"routines/tasks/{dress.Id}");
		Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
		Assert.Equal(shower.Id, Assert.Single(await client.GetAsync<List<RoutineTaskView>>("routines/tasks")).Id);
	}

	/// <summary>
	/// Verifies the feature gate, invalid input and ownership.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Routine_OffInvalidOrForeign_IsRefused()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "routines/tasks");
		await client.EnableAsync("Routines");
		await other.EnableAsync("Routines");
		var task = await PlanningApi.AddTaskAsync(client, "Shower");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Routines.Task.Invalid", HttpMethod.Post, "routines/tasks", PlanningApi.Task("Long", 241));
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Routines.Task.NotFound", HttpMethod.Put, $"routines/tasks/{task.Id}", PlanningApi.Task("Mine"));
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Routines.Task.NotFound", HttpMethod.Delete, $"routines/tasks/{task.Id}");
	}

	/// <summary>
	/// Verifies that the export holds the routine section.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Export_WithTask_HoldsRoutineSection()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Routines");
		await PlanningApi.AddTaskAsync(client, "Shower");

		var export = await client.GetAsync<AccountExport>("account/export");

		var routines = (JsonElement)export.Sections["routines"];
		Assert.Equal("Shower", routines.GetProperty("tasks")[0].GetProperty("name").GetString());
	}
	#endregion

	#region Concurrency Tests
	/// <summary>
	/// Verifies that writes made at the same time cannot pass the limit of the routine together.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Create_InParallel_KeepsTheLimit()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Routines");
		var firsts = await Task.WhenAll(Enumerable.Range(0, 4).Select(number => client.SendAsync(HttpMethod.Post, "routines/tasks", PlanningApi.Task($"First {number}"))));
		var present = firsts.Count(response => response.StatusCode == HttpStatusCode.OK);
		for (var number = present; number < 49; number++)
		{
			await PlanningApi.AddTaskAsync(client, $"Task {number}");
		}

		var lasts = await Task.WhenAll(Enumerable.Range(0, 6).Select(number => client.SendAsync(HttpMethod.Post, "routines/tasks", PlanningApi.Task($"Last {number}"))));

		Assert.All(firsts.Concat(lasts), response => Assert.Contains(response.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }));
		Assert.Equal(50, (await client.GetAsync<List<RoutineTaskView>>("routines/tasks")).Count);
		Assert.Single(lasts, response => response.StatusCode == HttpStatusCode.OK);
		foreach (var response in firsts.Concat(lasts))
		{
			response.Dispose();
		}
	}
	#endregion
}
