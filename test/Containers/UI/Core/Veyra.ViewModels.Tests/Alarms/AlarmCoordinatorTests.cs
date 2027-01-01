namespace Veyra.ViewModels.Tests.Alarms;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks how alarms are read, registered on the phone and restored.
/// </summary>
public sealed class AlarmCoordinatorTests : IDisposable
{
	#region Static Instances
	/// <summary>
	/// The time of the checks.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 8, 0, 0, TimeSpan.Zero);
	#endregion

	#region Fields
	/// <summary>
	/// The server.
	/// </summary>
	private readonly FakeApi api = new();

	/// <summary>
	/// The phone.
	/// </summary>
	private readonly FakeAlarmPhone phone = new();

	/// <summary>
	/// The signed-in account.
	/// </summary>
	private readonly FakeSessions sessions = new();

	/// <summary>
	/// The subject.
	/// </summary>
	private readonly AlarmCoordinator coordinator;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmCoordinatorTests"/> class.
	/// </summary>
	public AlarmCoordinatorTests()
	{
		coordinator = new AlarmCoordinator(new MemoryFile(), api, phone, phone, sessions, new FakeLocalizer(), new FixedClock(Now));
		api.Answers[Endpoints.Alarms().Path] = new AlarmSchedule(1, [Alarm()]);
	}
	#endregion

	#region Tests
	/// <summary>
	/// The newest report is kept and announced, and goes with the session.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Latest_ReconciledThenSignedOut_IsAnnouncedAndCleared()
	{
		List<AlarmReport?> announced = [];
		coordinator.LatestChanged += (_, _) => announced.Add(coordinator.Latest);

		var synchronized = await coordinator.SynchronizeAsync(CancellationToken.None);
		var restored = await coordinator.RestoreAsync(CancellationToken.None);
		sessions.State = Veyra.ViewModels.Sessions.SessionState.Ended;
		await coordinator.SynchronizeAsync(CancellationToken.None);

		Assert.Equal([synchronized, restored, null], announced);
		Assert.Null(coordinator.Latest);
	}

	/// <summary>
	/// A restart registers the stored alarms again without a connection or a session.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task RestoreAsync_AfterRestart_RegistersStoredAlarms()
	{
		await coordinator.SynchronizeAsync(CancellationToken.None);
		sessions.State = Veyra.ViewModels.Sessions.SessionState.Ended;

		await coordinator.RestoreAsync(CancellationToken.None);

		Assert.Equal(2, phone.Registered.Count);
		Assert.Equal(phone.Registered[0].RequestCode, phone.Registered[1].RequestCode);
		Assert.Single(api.Calls);
	}

	/// <summary>
	/// An alarm that the phone refuses is shown as missing and tried again.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_PhoneRefuses_ReportsMissingAndRetries()
	{
		phone.IsRefusing = true;
		var first = await coordinator.SynchronizeAsync(CancellationToken.None);
		phone.IsRefusing = false;

		await coordinator.SynchronizeAsync(CancellationToken.None);

		Assert.Equal(AlarmDeliveryStatus.Missing, Assert.Single(first!.Statuses).Delivery);
		Assert.Single(phone.Registered);
	}

	/// <summary>
	/// Signing out cancels every alarm on the phone.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ClearAsync_WithAlarms_CancelsThem()
	{
		await coordinator.SynchronizeAsync(CancellationToken.None);

		await coordinator.ClearAsync(CancellationToken.None);

		Assert.Equal(phone.Registered[0].RequestCode, Assert.Single(phone.Cancelled));
	}

	/// <summary>
	/// A removed plan, which the server answers as revision zero, cancels the alarms it had.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SynchronizeAsync_PlanRemoved_CancelsAlarms()
	{
		await coordinator.SynchronizeAsync(CancellationToken.None);
		api.Answers[Endpoints.Alarms().Path] = new AlarmSchedule(0, []);

		await coordinator.SynchronizeAsync(CancellationToken.None);

		Assert.Single(phone.Cancelled);
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => coordinator.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds tomorrow's alarm.
	/// </summary>
	/// <returns>An alarm due in the future.</returns>
	private static AlarmView Alarm() =>
		new(Guid.NewGuid(), new DateOnly(2026, 12, 30), new TimeOnly(6, 30), "Europe/Brussels", Now.AddDays(1), ClockChange.None);
	#endregion
}
