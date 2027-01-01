namespace Veyra.ViewModels.Tests.Device;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what is armed for a registration, a restart and a cancellation.
/// </summary>
public sealed class AlarmRegistrarTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The instant the tests start at.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2026, 12, 29, 6, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// The folder of the alarm book.
	/// </summary>
	private readonly string folder = Directory.CreateTempSubdirectory().FullName;

	/// <summary>
	/// The occurrence under test.
	/// </summary>
	private readonly Guid id = Guid.NewGuid();

	/// <summary>
	/// The controllable clock.
	/// </summary>
	private readonly FakeTimeProvider clock = new(Now);

	/// <summary>
	/// The phone.
	/// </summary>
	private readonly FakeAlarmPlatform phone = new();

	/// <summary>
	/// The alarm book.
	/// </summary>
	private readonly AlarmBook book;

	/// <summary>
	/// The registrar.
	/// </summary>
	private readonly AlarmRegistrar registrar;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmRegistrarTests"/> class.
	/// </summary>
	public AlarmRegistrarTests()
	{
		book = new AlarmBook(Path.Combine(folder, "book.json"));
		registrar = new AlarmRegistrar(book, phone, clock, NullLogger<AlarmRegistrar>.Instance);
	}
	#endregion

	#region Registration Tests
	/// <summary>
	/// Verifies that a wake alarm gets an inexact backup one minute after it.
	/// </summary>
	[Fact]
	public void Register_WakeAlarm_ArmsItAndABackupOneMinuteLater()
	{
		Assert.True(registrar.Register(Registration(Now.AddHours(1)), null));
		Assert.Equal(Now.AddHours(1), phone.Armed[1].At);
		Assert.Equal(Now.AddHours(1).AddMinutes(1), phone.Backups[1]);
	}

	/// <summary>
	/// Verifies that an alarm that is only a notification has no backup.
	/// </summary>
	[Fact]
	public void Register_InexactAlarm_HasNoBackup()
	{
		registrar.Register(Registration(Now.AddHours(1)), null);
		registrar.Register(Registration(Now.AddHours(1)) with { IsExact = false }, null);
		Assert.Empty(phone.Backups);
	}

	/// <summary>
	/// Verifies that a dismissed occurrence that waits to be recorded does not ring again.
	/// </summary>
	[Fact]
	public void Register_DueAfterDismissal_DoesNotArm()
	{
		registrar.Register(Registration(Now.AddMinutes(-1)), null);
		phone.Armed.Clear();
		book.End(new DeliveryEvent(DeliveryEventKind.Dismissed, 1, id));
		Assert.True(registrar.Register(Registration(Now.AddMinutes(-1)), null));
		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that a registration for a later instant drops the events of the earlier one.
	/// </summary>
	[Fact]
	public void Register_LaterInstant_SupersedesWaitingEvents()
	{
		book.Hold(new DeliveryEvent(DeliveryEventKind.Dismissed, 1, id));
		registrar.Register(Registration(Now.AddHours(1)), null);
		Assert.Empty(book.Waiting());
		Assert.Single(phone.Armed);
	}

	/// <summary>
	/// Verifies that the sounding alarm is not armed again.
	/// </summary>
	[Fact]
	public void Register_DueWhileSounding_LeavesItAlone()
	{
		Assert.True(registrar.Register(Registration(Now.AddMinutes(-1)), 1));
		Assert.Empty(phone.Armed);
	}

	/// <summary>
	/// Verifies that after a restart a refused wake alarm still becomes a late notification.
	/// </summary>
	[Fact]
	public void ArmStored_ExactRefused_ArmsAnInexactOne()
	{
		registrar.Register(Registration(Now.AddHours(1)), null);
		phone.Disarm(1);
		phone.RefusesExact = true;
		registrar.ArmStored(null);
		Assert.False(phone.Armed[1].Alarm.IsExact);
	}

	/// <summary>
	/// Verifies that an alarm that never sounded and is past the late window is announced as missed, not dropped.
	/// </summary>
	[Fact]
	public void ArmStored_AlarmPastTheLateWindow_IsMissedWithANotice()
	{
		registrar.Register(Registration(Now.AddHours(1)), null);
		clock.Advance(TimeSpan.FromHours(2));
		registrar.ArmStored(null);
		Assert.Single(phone.Missed);
		Assert.Equal(DeliveryEventKind.Missed, Assert.Single(book.Waiting()).Kind);
		Assert.Empty(book.All());
	}

	/// <summary>
	/// Verifies that the person is warned when kept alarms can no longer wake them.
	/// </summary>
	[Fact]
	public void HasLostExact_KeptAlarmWithoutPermission_IsTrue()
	{
		Assert.False(registrar.HasLostExact(canScheduleExactAlarms: false));
		registrar.Register(Registration(Now.AddHours(1)), null);
		Assert.True(registrar.HasLostExact(canScheduleExactAlarms: false));
		Assert.False(registrar.HasLostExact(canScheduleExactAlarms: true));
	}

	/// <summary>
	/// Verifies that a cancelled registration leaves neither the alarm nor its backup.
	/// </summary>
	[Fact]
	public void Cancel_Range_DisarmsAlarmAndBackup()
	{
		registrar.Register(Registration(Now.AddHours(1)), null);
		registrar.Cancel(1, 999);
		Assert.Empty(phone.Armed);
		Assert.Empty(phone.Backups);
		Assert.Empty(book.All());
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Directory.Delete(folder, recursive: true);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Makes a wake alarm registration.
	/// </summary>
	/// <param name="at">When it rings.</param>
	/// <returns>The registration.</returns>
	private AlarmRegistration Registration(DateTimeOffset at) => new(1, id, at, new TimeOnly(7, 0), "Europe/Brussels", true, "Title", "Body");
	#endregion
}
