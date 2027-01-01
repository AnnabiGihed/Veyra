namespace Veyra.ApiService.Tests.Features.Setup;

using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Features.Today;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Setup;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies which setup steps the API reports and when it reminds of them.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class SetupTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The code of the setup reminder.
	/// </summary>
	private const string ReminderCode = "Setup";

	/// <summary>
	/// The reminders of the next days, which always hold a Sunday morning that has not passed.
	/// </summary>
	private const string EightDays = "reminders?days=8";
	#endregion

	#region Step Tests
	/// <summary>
	/// Verifies that a new account is asked to choose features first.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task GetSetup_NewAccount_AsksForFeatures()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		Assert.Equal([SetupStep.Features], await MissingAsync(client));
	}

	/// <summary>
	/// Verifies that only the features that are on are asked about, in the fixed order, and that a filled step disappears.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task GetSetup_FeaturesOn_ListsOnlyTheirSteps()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Hydration");
		var withoutNeeds = await MissingAsync(client);
		await client.EnableAsync("Shopping");
		await client.EnableAsync("Meals");
		await client.EnableAsync("HealthProfile");
		await client.EnableAsync("Sleep");
		var before = await MissingAsync(client);

		await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile());
		var withoutPlan = await MissingAsync(client);
		await PlanningApi.ConfirmPlanAsync(client);

		Assert.Empty(withoutNeeds);
		Assert.Equal([SetupStep.Sleep, SetupStep.Body, SetupStep.Meals, SetupStep.Shopping], before);
		Assert.Equal(before, withoutPlan);
		Assert.Equal([SetupStep.Body, SetupStep.Meals, SetupStep.Shopping], await MissingAsync(client));
	}

	/// <summary>
	/// Verifies that the body step stays open until the person answers the proposed target.
	/// </summary>
	/// <param name="answer">The answer.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData("confirm")]
	[InlineData("rejection")]
	public async Task GetSetup_TargetAnswered_CompletesBody(string answer)
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		var waiting = await MissingAsync(client);

		using var answered = await client.SendAsync(HttpMethod.Post, $"health/targets/proposals/{proposal.Target?.Id}/{answer}", body: null);
		answered.EnsureSuccessStatusCode();

		Assert.Equal([SetupStep.Body], waiting);
		Assert.Empty(await MissingAsync(client));
	}

	/// <summary>
	/// Verifies that someone who gets no target because of a health concern is not asked for a weight or a target.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task GetSetup_HealthConcern_CompletesBody()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("HealthProfile");
		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", HealthApi.Profile(0, "Diabetes"));

		Assert.Empty(await MissingAsync(client));
	}
	#endregion

	#region Reminder Tests
	/// <summary>
	/// Verifies that one reminder a week is planned in the account's language while something is missing, and none after it
	/// is filled in.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_MissingStep_PlansOneSundayUntilFilled()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		await DayApi.AllowAllAsync(client);

		var missing = await SetupRemindersAsync(client);
		await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile());
		await PlanningApi.ConfirmPlanAsync(client);

		Assert.InRange(missing.Count, 1, 2);
		Assert.All(missing, reminder =>
		{
			Assert.Equal(DayOfWeek.Sunday, reminder.AtUtc.DayOfWeek);
			Assert.Equal(ReminderCategory.CheckIn, reminder.Category);
			Assert.Equal("Some information is missing. Open Veyra to complete your setup.", Assert.Single(reminder.Items).Name);
		});
		Assert.Empty(await SetupRemindersAsync(client));
	}

	/// <summary>
	/// Verifies that an account without features, or with check-in reminders off, is left alone.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_NoFeatureOrSwitchedOff_PlansNothing()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var settings = await DayApi.AllowAllAsync(client);
		var withoutFeatures = await SetupRemindersAsync(client);
		await client.EnableAsync("Sleep");

		await client.SendAsync<object>(HttpMethod.Put, "notifications/settings", DayApi.Settings(settings.Version, disabled: "CheckIn"));

		Assert.Empty(withoutFeatures);
		Assert.Empty(await SetupRemindersAsync(client));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the unfinished steps.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <returns>The steps.</returns>
	private static async Task<IReadOnlyList<SetupStep>> MissingAsync(ApiClient client) =>
		(await client.GetAsync<SetupView>("setup").ConfigureAwait(false)).Missing;

	/// <summary>
	/// Reads the planned setup reminders.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <returns>The reminders.</returns>
	private static async Task<IReadOnlyList<ScheduledReminder>> SetupRemindersAsync(ApiClient client)
	{
		var view = await client.GetAsync<ReminderScheduleView>(EightDays).ConfigureAwait(false);
		return [.. view.Reminders.Where(reminder => reminder.Items.Any(item => string.Equals(item.Code, ReminderCode, StringComparison.Ordinal)))];
	}
	#endregion
}
