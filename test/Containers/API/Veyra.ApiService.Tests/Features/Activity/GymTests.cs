namespace Veyra.ApiService.Tests.Features.Activity;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Activity.GetExerciseList;
using Veyra.Application.Features.Activity.GetGymHistory;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies the exercise list and gym sessions over HTTP.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class GymTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The path that logs a session.
	/// </summary>
	private const string SessionsPath = "activity/sessions";

	/// <summary>
	/// The path of the gym history.
	/// </summary>
	private const string HistoryPath = "activity/gym-history";
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that the list is refused while activity tracking is off and is named in the language of the account.
	/// </summary>
	/// <returns>A task that completes when the list is read.</returns>
	[Fact]
	public async Task Exercises_LanguageOfTheAccount_IsUsed()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "activity/exercises");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, HistoryPath);
		await client.EnableAsync("Activity");
		using var changed = await client.SendAsync(HttpMethod.Put, "account/preferences", new { language = "French", timeZoneId = "Europe/Brussels" });

		var list = await client.GetAsync<ExerciseListView>("activity/exercises");

		Assert.True(changed.IsSuccessStatusCode);
		Assert.Contains(new ExerciseView("push-up", "Pompes", BodyArea.Chest, ExerciseMeasure.Reps), list.Exercises);
		Assert.Contains(list.Workouts, workout => string.Equals(workout.Name, "Jambes", StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that exercises are stored with their sets, come back as the last time, are exported, stay private and leave
	/// with the session.
	/// </summary>
	/// <returns>A task that completes when the session is deleted.</returns>
	[Fact]
	public async Task LogSession_Exercises_AreKeptUntilDeleted()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Activity");
		await other.EnableAsync("Activity");
		object[] exercises =
		[
			new { code = "barbell-bench-press", measure = "WeightAndReps", sets = new[] { new { reps = 10, weightKg = 62.5 }, new { reps = 8, weightKg = 65.0 } } },
			new { name = "Rope pull", measure = "Time", sets = new[] { new { seconds = 45 } } },
		];

		await client.PostAsync<SessionView>(SessionsPath, Session(-2, [new { code = "barbell-bench-press", measure = "WeightAndReps", sets = new[] { new { reps = 5, weightKg = 50 } } }]));
		var session = await client.PostAsync<SessionView>(SessionsPath, Session(-1, exercises));
		var history = await client.GetAsync<GymHistoryView>(HistoryPath);
		var hidden = await other.GetAsync<GymHistoryView>(HistoryPath);
		var export = await client.GetAsync<AccountExport>("account/export");
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"{SessionsPath}/{session.Id}");
		var after = await client.GetAsync<GymHistoryView>(HistoryPath);

		Assert.Equal(new ExerciseSet(10, 62.5m), session.Exercises[0].Sets[0]);
		Assert.Equal(2, history.Exercises.Count);
		Assert.Equal("barbell-bench-press", history.Exercises[0].Exercise.Code);
		Assert.Equal(8, history.Exercises[0].Exercise.Sets[1].Reps);
		Assert.Equal(session.StartedAtUtc, history.Exercises[0].StartedAtUtc);
		Assert.Equal(session.Id, history.Sessions[0].Id);
		Assert.Empty(hidden.Exercises);
		var exported = ((JsonElement)export.Sections["activity"]).GetProperty("sessions")[1].GetProperty("exercises");
		Assert.Equal("Rope pull", exported[1].GetProperty("name").GetString());
		Assert.True(deleted.IsSuccessStatusCode);
		Assert.Equal(5, Assert.Single(after.Exercises).Exercise.Sets[0].Reps);
	}

	/// <summary>
	/// Verifies that an unknown exercise, another measure and sets without their values are refused, and that a walk still
	/// needs no exercises.
	/// </summary>
	/// <returns>A task that completes when every request is answered.</returns>
	[Fact]
	public async Task LogSession_WrongExercises_AreRefused()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Activity");
		var sets = new[] { new { reps = 10, weightKg = 20 } };

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Exercise.Unknown", HttpMethod.Post, SessionsPath, Session(-1, [new { code = "moon-walk", measure = "WeightAndReps", sets }]));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Exercise.Unknown", HttpMethod.Post, SessionsPath, Session(-1, [new { code = "barbell-bench-press", measure = "Reps", sets }]));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Exercises.Invalid", HttpMethod.Post, SessionsPath, Session(-1, [new { code = "plank", measure = "Time", sets }]));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, SessionsPath, Session(-1, [new { code = "plank", measure = "Time", sets = (object?)null }]));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Exercises.Invalid", HttpMethod.Post, SessionsPath, Session(-1, [new { code = "plank", measure = "Time", sets = new object?[] { null } }]));
		var empty = await client.PostAsync<SessionView>(SessionsPath, Session(-1, []));

		Assert.Empty(empty.Exercises);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds an hour in the gym.
	/// </summary>
	/// <param name="dayOffset">The day, counted from today.</param>
	/// <param name="exercises">The exercises.</param>
	/// <returns>The request body.</returns>
	private static object Session(int dayOffset, object[] exercises) => new
	{
		kind = "Strength",
		minutes = 60,
		startedAtUtc = $"{HealthApi.Date(dayOffset)}T12:00:00Z",
		source = "Manual",
		exercises,
		operationId = Guid.CreateVersion7(),
		recordedAtUtc = DateTimeOffset.UtcNow,
	};
	#endregion
}
