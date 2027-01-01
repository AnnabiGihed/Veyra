namespace Veyra.Shared.Tests.Fakes;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for every Android adapter.
/// </summary>
public sealed class FakePhone : IContentProtector, IGoogleSignInProvider, IAlarmScheduler, IReminderScheduler, IDevicePermissions, IDeviceZone, IDeviceLocation,
	IConnectivity, IExportSaver, IPushRegistration, IHealthConnectReader
{
	#region IDeviceLocation Implementation
	/// <summary>
	/// Gets or sets the position the phone reports, or <see langword="null"/> when it finds none.
	/// </summary>
	public CoarsePosition? Position { get; set; }

	/// <summary>
	/// Gets or sets why there is no position.
	/// </summary>
	public LocationProblem LocationProblem { get; set; } = LocationProblem.NotFound;

	/// <inheritdoc />
	public Task<LocationReading> GetCoarsePositionAsync(CancellationToken cancellationToken) =>
		Task.FromResult(Position is { } position ? LocationReading.At(position) : LocationReading.Without(LocationProblem));

	/// <summary>
	/// Gets the problem whose settings page was opened last, or null.
	/// </summary>
	public LocationProblem? OpenedSettings { get; private set; }

	/// <inheritdoc />
	public Task OpenSettingsAsync(LocationProblem problem, CancellationToken cancellationToken)
	{
		OpenedSettings = problem;
		return Task.CompletedTask;
	}
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets what Health Connect answers.
	/// </summary>
	public HealthConnectAvailability Health { get; set; } = HealthConnectAvailability.NotAvailable;

	/// <summary>
	/// Gets or sets a value indicating whether access to Health Connect is granted.
	/// </summary>
	public bool IsHealthGranted { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether reading Health Connect fails.
	/// </summary>
	public bool IsHealthUnreadable { get; set; }

	/// <inheritdoc />
	public bool IsOnline { get; private set; } = true;

	/// <inheritdoc />
	public bool IsConfigured { get; set; } = true;

	/// <inheritdoc />
	public string TimeZoneId => "Europe/Brussels";

	/// <summary>
	/// Gets or sets what Android allows.
	/// </summary>
	public AlarmPermissions Permissions { get; set; } = new(true, true, true);

	/// <summary>
	/// Gets how many permission prompts and alarm registrations happened.
	/// </summary>
	public int Intrusions { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Changes the network state.
	/// </summary>
	/// <param name="isOnline">Whether there is a network.</param>
	public void SetOnline(bool isOnline)
	{
		IsOnline = isOnline;
		Changed?.Invoke(this, EventArgs.Empty);
	}
	#endregion

	#region IContentProtector Implementation
	/// <inheritdoc />
	public byte[] Protect(byte[] content) => content;

	/// <inheritdoc />
	public byte[] Unprotect(byte[] sealedContent) => sealedContent;
	#endregion

	#region IGoogleSignInProvider Implementation
	/// <inheritdoc />
	public Task<GoogleIdentity> SignInAsync(string nonce, CancellationToken cancellationToken) =>
		Task.FromResult(new GoogleIdentity(null, SignInFailure.Cancelled));

	/// <inheritdoc />
	public Task SignOutAsync(CancellationToken cancellationToken) => Task.CompletedTask;
	#endregion

	#region IAlarmScheduler Implementation
	/// <inheritdoc />
	public Task<bool> RegisterAsync(AlarmRegistration registration, CancellationToken cancellationToken)
	{
		Intrusions++;
		return Task.FromResult(true);
	}

	/// <inheritdoc />
	public Task CancelAsync(int requestCode, Guid stableId, CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task CancelRangeAsync(int firstRequestCode, int lastRequestCode, CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task<bool> NotifyMissedAsync(MissedAlarmNotice notice, CancellationToken cancellationToken) => Task.FromResult(true);

	/// <inheritdoc />
	public Task<bool> ScheduleTestAsync(TimeSpan delay, string title, CancellationToken cancellationToken) => Task.FromResult(true);
	#endregion

	#region IReminderScheduler Implementation
	/// <inheritdoc />
	public Task<bool> ScheduleAsync(ReminderRegistration registration, CancellationToken cancellationToken) => Task.FromResult(true);
	#endregion

	#region IDevicePermissions Implementation
	/// <inheritdoc />
	public Task<AlarmPermissions> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(Permissions);

	/// <inheritdoc />
	public Task<bool> RequestNotificationsAsync(CancellationToken cancellationToken)
	{
		Intrusions++;
		return Task.FromResult(true);
	}

	/// <inheritdoc />
	public Task OpenExactAlarmSettingsAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task OpenFullScreenSettingsAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task OpenNotificationSettingsAsync(CancellationToken cancellationToken) => Task.CompletedTask;
	#endregion

	#region IExportSaver Implementation
	/// <inheritdoc />
	public Task<bool> SaveAsync(string fileName, byte[] content, CancellationToken cancellationToken) => Task.FromResult(true);
	#endregion

	#region IPushRegistration Implementation
	/// <inheritdoc />
	public Task<string?> GetTokenAsync(CancellationToken cancellationToken) => Task.FromResult<string?>(null);
	#endregion

	#region IHealthConnectReader Implementation
	/// <inheritdoc />
	public Task<HealthConnectAvailability> GetAvailabilityAsync(CancellationToken cancellationToken) =>
		Task.FromResult(Health);

	/// <inheritdoc />
	public Task<bool> RequestAccessAsync(CancellationToken cancellationToken) => Task.FromResult(IsHealthGranted);

	/// <inheritdoc />
	public Task<HealthBatch> ReadAsync(DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken cancellationToken) =>
		IsHealthUnreadable
			? Task.FromException<HealthBatch>(new HealthReadException("The fake cannot read."))
			: Task.FromResult(new HealthBatch([], [], [], [], 0));
	#endregion
}
