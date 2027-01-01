namespace Veyra.ApiService.Tests.Features.Scheduling;

using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Routines;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Prepares the planning data that the API tests share.
/// </summary>
internal static class PlanningApi
{
	#region Public Methods
	/// <summary>
	/// Gives a profile that works on site every day, by default from 09:00, with a free-day wake for holidays.
	/// </summary>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <param name="earliestWake">The earliest wake, or <see langword="null"/>.</param>
	/// <param name="start">The start of work.</param>
	/// <param name="commuteMinutes">The commute.</param>
	/// <returns>A sleep profile with working days and a commute.</returns>
	public static object Profile(int expectedVersion = 0, string? earliestWake = null, string start = "09:00:00", int commuteMinutes = 30) => new
	{
		expectedVersion,
		days = Enum.GetValues<DayOfWeek>().Select(day => new { day, location = "OnSite", start, end = "17:00:00" }).ToList(),
		commuteMode = "Bike",
		commuteMinutes,
		arrivalBufferMinutes = 10,
		variabilityBufferMinutes = 10,
		sleepNeedMinutes = 480,
		sleepOnsetMinutes = 15,
		windDownMinutes = 30,
		getUpMinutes = 10,
		morningBufferMinutes = 10,
		freeDayWake = "08:00:00",
		earliestWake,
	};

	/// <summary>
	/// Gives a routine task on every day.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <param name="minutes">The duration.</param>
	/// <param name="dependsOnId">The task done first.</param>
	/// <returns>A routine task, optionally depending on another one.</returns>
	public static object Task(string name, int minutes = 15, Guid? dependsOnId = null) => new
	{
		name,
		category = "Hygiene",
		durationMinutes = minutes,
		isRequired = true,
		placement = "Morning",
		days = Enum.GetValues<DayOfWeek>(),
		dependsOnId,
	};

	/// <summary>
	/// Signs in a person with sleep and routines on and a saved profile.
	/// </summary>
	/// <param name="server">The server.</param>
	/// <returns>The client.</returns>
	public static async Task<ApiClient> CreatePlannerAsync(PostgresServer server)
	{
		var client = await server.Api.CreateSignedInClientAsync().ConfigureAwait(false);
		await client.EnableAsync("Sleep", "Routines").ConfigureAwait(false);
		await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", Profile()).ConfigureAwait(false);
		return client;
	}

	/// <summary>
	/// Adds a routine task.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <param name="name">The name.</param>
	/// <returns>A task that yields the added routine task.</returns>
	public static Task<RoutineTaskView> AddTaskAsync(ApiClient client, string name) => client.PostAsync<RoutineTaskView>("routines/tasks", Task(name));

	/// <summary>
	/// Proposes and confirms a plan, accepting conflicts and clock changes.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <returns>The confirmed plan.</returns>
	public static async Task<PlanView> ConfirmPlanAsync(ApiClient client)
	{
		var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null).ConfigureAwait(false);
		return await client
			.PostAsync<PlanView>($"schedule/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version, acceptConflicts = true })
			.ConfigureAwait(false);
	}

	/// <summary>
	/// Gives a replayable check-off.
	/// </summary>
	/// <param name="operationId">The identifier of the action.</param>
	/// <param name="isCompleted">Whether the task was done.</param>
	/// <returns>A completion of a task occurrence.</returns>
	public static object Completion(Guid operationId, bool isCompleted = true) =>
		new { operationId, recordedAtUtc = DateTimeOffset.UtcNow, isCompleted };
	#endregion
}
