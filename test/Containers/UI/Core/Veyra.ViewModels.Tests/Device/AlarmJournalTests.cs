namespace Veyra.ViewModels.Tests.Device;

using Veyra.ViewModels.Device;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that recording waits for the unlock and never fails its caller.
/// </summary>
public sealed class AlarmJournalTests
{
	#region Recording Tests
	/// <summary>
	/// Verifies that nothing is recorded before the first unlock.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task FlushAsync_Locked_WaitsForTheUnlock()
	{
		var log = new FakeDeliveryLog();
		var isUnlocked = false;
		var journal = new AlarmJournal(log, () => isUnlocked);
		await journal.FlushAsync(default);
		Assert.Equal(0, log.Applied);
		isUnlocked = true;
		await journal.FlushAsync(default);
		Assert.Equal(1, log.Applied);
	}

	/// <summary>
	/// Verifies that a failing record does not reach the alarm.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task FlushAsync_LogFails_DoesNotThrow()
	{
		var journal = new AlarmJournal(new FakeDeliveryLog { IsFailing = true }, () => true);
		Assert.Null(await Record.ExceptionAsync(() => journal.FlushAsync(default)));
	}

	/// <summary>
	/// Verifies that a failing record is logged by its type, without its message.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task FlushAsync_LogFails_LogsTheTypeOnly()
	{
		var logger = new RecordingLogger<AlarmJournal>();
		var journal = new AlarmJournal(new FakeDeliveryLog { IsFailing = true }, () => true, logger);
		await journal.FlushAsync(default);
		var entry = Assert.Single(logger.Entries);
		Assert.Contains(nameof(IOException), entry, StringComparison.Ordinal);
		Assert.DoesNotContain("No space", entry, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a cancelled recording stays cancelled for the caller.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task FlushAsync_Cancelled_Throws()
	{
		using var source = new CancellationTokenSource();
		await source.CancelAsync();
		var journal = new AlarmJournal(new FakeDeliveryLog(), () => true);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => journal.FlushAsync(source.Token));
	}
	#endregion
}
