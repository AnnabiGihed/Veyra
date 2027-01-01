namespace Veyra.ViewModels.Tests.Reminders;

using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies how reminders are scheduled, retried, kept when late, repaired and removed.
/// </summary>
public sealed class ReminderCoordinatorTests : IDisposable
{
	#region Static Instances
	/// <summary>
	/// The start of every test.
	/// </summary>
	private static readonly DateTimeOffset Start = new(2026, 12, 29, 8, 0, 0, TimeSpan.Zero);
	#endregion

	#region Fields
	/// <summary>
	/// The controllable time.
	/// </summary>
	private readonly FakeTimeProvider clock = new(Start);

	/// <summary>
	/// The protected file in memory.
	/// </summary>
	private readonly MemoryFile file = new();

	/// <summary>
	/// The fake server.
	/// </summary>
	private readonly FakeApi api = new();

	/// <summary>
	/// The fake Android.
	/// </summary>
	private readonly FakeReminderPhone phone = new();

	/// <summary>
	/// The session under test or its stand-in.
	/// </summary>
	private readonly FakeSessions sessions = new();

	/// <summary>
	/// The coordinator under test.
	/// </summary>
	private readonly ReminderCoordinator coordinator;

	/// <summary>
	/// A reminder one hour after the start.
	/// </summary>
	private readonly ScheduledReminder reminder = new(
		Guid.NewGuid(), ReminderCategory.Meal, Start.AddHours(1), [new ReminderItem(Guid.NewGuid(), "Meal", "Soup", 0)]);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ReminderCoordinatorTests"/> class with one reminder..
	/// </summary>
	public ReminderCoordinatorTests()
	{
		coordinator = new ReminderCoordinator(file, api, phone, sessions, new FakeLocalizer(), clock, phone);
		Serve(reminder);
	}
	#endregion

	#region Night Tests
	/// <summary>
	/// A started night silences reminders up to its end, except medicines and supplements, and keeps the others stored.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RestoreAsync_StartedNight_SilencesUntilItEnds()
	{
		var dose = reminder with { Id = Guid.NewGuid(), Category = ReminderCategory.Supplement };
		var later = reminder with { Id = Guid.NewGuid(), AtUtc = Start.AddHours(10) };
		Serve(reminder, dose, later);
		using var drafts = new DraftStore(new MemoryFile(), sessions);
		using var nightly = new ReminderCoordinator(file, api, phone, sessions, new FakeLocalizer(), clock, phone, drafts);
		await nightly.SynchronizeAsync(default);
		Assert.Equal(3, phone.Armed.Count);

		await drafts.UpdateAsync(state => state with { Night = new StartedNight(Guid.NewGuid(), Start, Start.AddHours(9)) }, default);
		await nightly.RestoreAsync(default);
		Assert.Equal(2, phone.Armed.Count);

		await drafts.UpdateAsync(state => state with { Night = null }, default);
		await nightly.RestoreAsync(default);
		Assert.Equal(3, phone.Armed.Count);
	}
	#endregion

	#region Scheduling Tests
	/// <summary>
	/// Verifies that an unchanged reminder is not scheduled twice.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_Unchanged_SchedulesOnce()
	{
		await coordinator.SynchronizeAsync(default);
		await coordinator.SynchronizeAsync(default);

		Assert.Equal(1, phone.Attempts);
	}

	/// <summary>
	/// Verifies that changed content at the same time is scheduled again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_ContentChanged_SchedulesAgain()
	{
		await coordinator.SynchronizeAsync(default);
		Serve(reminder with { Items = [new ReminderItem(Guid.NewGuid(), "Meal", "Salad", 0)] });

		await coordinator.SynchronizeAsync(default);

		Assert.Equal("Salad", Assert.Single(phone.Armed.Values).Body);
	}

	/// <summary>
	/// Verifies that a refused reminder is tried again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_Refused_RetriesNextTime()
	{
		phone.IsRefusing = true;
		await coordinator.SynchronizeAsync(default);
		phone.IsRefusing = false;

		await coordinator.SynchronizeAsync(default);

		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that a late reminder the server no longer lists stays for the grace period and is then removed.
	/// </summary>
	/// <param name="minutesLater">How long after the start the run happens.</param>
	/// <param name="armed">How many stay scheduled.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(90, 1)]
	[InlineData(91, 0)]
	public async Task SynchronizeAsync_LateReminder_KeptForGracePeriod(int minutesLater, int armed)
	{
		await coordinator.SynchronizeAsync(default);
		clock.Advance(TimeSpan.FromMinutes(minutesLater));
		Serve();

		await coordinator.SynchronizeAsync(default);

		Assert.Equal(armed, phone.Armed.Count);
		Assert.Equal(1, phone.Attempts);
	}

	/// <summary>
	/// Verifies that a reminder of a category this version does not know is left out without failing the others.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_UnknownCategory_SchedulesTheOthers()
	{
		Serve(reminder, reminder with { Id = Guid.NewGuid(), Category = (ReminderCategory)(-1) });

		await coordinator.SynchronizeAsync(default);

		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that a disabled feature, which empties the list, removes the future reminders.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_ListEmptied_Cancels()
	{
		await coordinator.SynchronizeAsync(default);
		Serve();

		await coordinator.SynchronizeAsync(default);

		Assert.Empty(phone.Armed);
	}
	#endregion

	#region Repair And Removal Tests
	/// <summary>
	/// Verifies that a stop during scheduling is repaired by the next run.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_Stopped_NextRunSchedules()
	{
		phone.IsStopping = true;
		await Assert.ThrowsAsync<InvalidOperationException>(() => coordinator.SynchronizeAsync(default));
		phone.IsStopping = false;

		await coordinator.RestoreAsync(default);

		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that reminders of another account are removed on restore.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RestoreAsync_OtherAccount_Cancels()
	{
		await coordinator.SynchronizeAsync(default);
		sessions.AccountId = Guid.NewGuid();

		await coordinator.RestoreAsync(default);

		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that clearing cancels and forgets everything.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ClearAsync_WithReminders_CancelsAndDeletes()
	{
		await coordinator.SynchronizeAsync(default);

		await coordinator.ClearAsync(default);

		Assert.Empty(phone.Armed);
		Assert.Null(file.Content);
	}

	/// <summary>
	/// Verifies that the reminders of an account that leaves are cancelled even when their stored list cannot be opened.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ClearAsync_ListUnreadable_StillCancelsEveryReminder()
	{
		await coordinator.SynchronizeAsync(default);
		file.IsUnavailable = true;

		await Assert.ThrowsAsync<IOException>(() => coordinator.ClearAsync(default));

		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that an answer that arrives after sign-out schedules nothing.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_SignedOutWhileFetching_SchedulesNothing()
	{
		api.OnSend = () => sessions.State = SessionState.SignedOut;

		await coordinator.SynchronizeAsync(default);

		Assert.Empty(phone.Armed);
		Assert.Null(file.Content);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => coordinator.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sets what the server answers next.
	/// </summary>
	/// <param name="reminders">The reminders the server plans.</param>
	private void Serve(params ScheduledReminder[] reminders) =>
		api.Answers[Endpoints.Reminders().Path] = new ReminderScheduleView(new DateOnly(2026, 12, 29), new DateOnly(2027, 1, 11), reminders, []);
	#endregion
}
