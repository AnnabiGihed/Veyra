namespace Veyra.ApiService.Tests.Features.Activity;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Activity;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies saved gym routines over HTTP.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class GymRoutineTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The path of the routines.
	/// </summary>
	private const string RoutinesPath = "activity/gym-routines";
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that a routine is saved, changed, exported, private and deleted.
	/// </summary>
	/// <returns>A task that completes when the routine is deleted.</returns>
	[Fact]
	public async Task Routine_SavedAndChanged_IsKeptUntilDeleted()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Activity");
		await other.EnableAsync("Activity");

		var created = await client.PostAsync<GymRoutineView>(RoutinesPath, Routine("Legs", 60));
		var renamed = await ChangeAsync(client, created, Routine("Leg day", 60));
		var heavier = await ChangeAsync(client, renamed, Routine("Leg day", 65));
		var path = $"{RoutinesPath}/{created.Id}";
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Activity.Routine.VersionMismatch", HttpMethod.Put, path, new { routine = Routine("Late", 60), expectedVersion = created.Version });
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Activity.Routine.NotFound", HttpMethod.Put, path, new { routine = Routine("Mine", 60), expectedVersion = heavier.Version });
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Activity.Routine.NotFound", HttpMethod.Delete, path);
		var hidden = await other.GetAsync<IReadOnlyList<GymRoutineView>>(RoutinesPath);
		var listed = Assert.Single(await client.GetAsync<IReadOnlyList<GymRoutineView>>(RoutinesPath));
		var export = await client.GetAsync<AccountExport>("account/export");
		using var deleted = await client.SendAsync(HttpMethod.Delete, path);

		Assert.Equal(created.Exercises[0].ChangedAtUtc, renamed.Exercises[0].ChangedAtUtc);
		Assert.True(heavier.Exercises[0].ChangedAtUtc > created.Exercises[0].ChangedAtUtc);
		Assert.Empty(hidden);
		Assert.Equal("Leg day", listed.Name);
		Assert.Equal(new ExerciseSet(5, 65), listed.Exercises[0].Sets[0]);
		Assert.Equal(120, listed.Exercises[0].RestSeconds);
		var exported = ((JsonElement)export.Sections["activity"]).GetProperty("gymRoutines")[0];
		Assert.Equal("Leg day", exported.GetProperty("name").GetString());
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
		Assert.Empty(await client.GetAsync<IReadOnlyList<GymRoutineView>>(RoutinesPath));
	}

	/// <summary>
	/// Verifies that routines need the feature, listed exercises and possible sets.
	/// </summary>
	/// <returns>A task that completes when every request is answered.</returns>
	[Fact]
	public async Task Create_WrongContent_IsRefused()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, RoutinesPath);
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, RoutinesPath, Routine("Legs", 60));
		await client.EnableAsync("Activity");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Exercise.Unknown", HttpMethod.Post, RoutinesPath, Routine("Legs", 60, "moon-walk"));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Routine.Invalid", HttpMethod.Post, RoutinesPath, Routine("Legs", 5000));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, RoutinesPath, new { name = "Legs" });
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Activity.Routine.NotFound", HttpMethod.Delete, $"{RoutinesPath}/{Guid.NewGuid()}");
	}

	/// <summary>
	/// Verifies that an account cannot save more routines than every phone can keep.
	/// </summary>
	/// <returns>A task that completes when the last routine is refused.</returns>
	[Fact]
	public async Task Create_MoreThanLimit_IsRefused()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Activity");
		for (var count = 0; count < GymRoutine.MaximumPerAccount; count++)
		{
			await client.PostAsync<GymRoutineView>(RoutinesPath, Routine("Legs", 60));
		}

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Routine.Limit", HttpMethod.Post, RoutinesPath, Routine("Legs", 60));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a routine with one exercise.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="weightKg">The weight of its set.</param>
	/// <param name="code">The exercise.</param>
	/// <returns>The request body.</returns>
	private static object Routine(string name, int weightKg, string code = "back-squat") => new
	{
		name,
		exercises = new[] { new { code, measure = "WeightAndReps", sets = new[] { new { reps = 5, weightKg } }, restSeconds = 120 } },
	};

	/// <summary>
	/// Changes a routine.
	/// </summary>
	/// <param name="client">The signed-in client.</param>
	/// <param name="routine">The routine as it was read.</param>
	/// <param name="content">The new content.</param>
	/// <returns>The changed routine.</returns>
	private static Task<GymRoutineView> ChangeAsync(ApiClient client, GymRoutineView routine, object content) =>
		client.SendAsync<GymRoutineView>(HttpMethod.Put, $"{RoutinesPath}/{routine.Id}", new { routine = content, expectedVersion = routine.Version });
	#endregion
}
