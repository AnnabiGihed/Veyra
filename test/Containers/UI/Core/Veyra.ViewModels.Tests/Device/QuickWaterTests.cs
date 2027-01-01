namespace Veyra.ViewModels.Tests.Device;

using Microsoft.Extensions.Logging.Abstractions;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the drink added from a notification or the widget.
/// </summary>
public sealed class QuickWaterTests
{
	#region Tests
	/// <summary>
	/// A signed-in tap stores one drink of the default amount.
	/// </summary>
	/// <returns>A task that completes when the test ends.</returns>
	[Fact]
	public async Task AddAsync_SignedIn_StoresTheDefaultAmount()
	{
		using var outbox = new OfflineOutbox(new MemoryFile(), new FakeApi(), new FakeSessions(), TimeProvider.System, NullLogger<OfflineOutbox>.Instance);
		var water = new QuickWater(new FakeSessions(), outbox, new RecordingRestore(), new FakeLocalizer(), NullLogger<QuickWater>.Instance);

		Assert.Equal(QuickWater.DefaultAmountMl, await water.AddAsync(WaterSource.Reminder, default));
	}

	/// <summary>
	/// Nothing is stored for a signed-out phone.
	/// </summary>
	/// <returns>A task that completes when the test ends.</returns>
	[Fact]
	public async Task AddAsync_SignedOut_StoresNothing()
	{
		var sessions = new FakeSessions { State = SessionState.SignedOut, AccountId = null };
		using var outbox = new OfflineOutbox(new MemoryFile(), new FakeApi(), sessions, TimeProvider.System, NullLogger<OfflineOutbox>.Instance);
		var water = new QuickWater(sessions, outbox, new RecordingRestore(), new FakeLocalizer(), NullLogger<QuickWater>.Instance);

		Assert.Null(await water.AddAsync(WaterSource.Reminder, default));
	}

	/// <summary>
	/// Verifies that a queued drink is confirmed even when sending it is cancelled.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task SendAsync_CancelledReplay_KeepsTheQueuedDrink()
	{
		var api = new FakeApi { OnSend = () => throw new OperationCanceledException() };
		using var outbox = new OfflineOutbox(new MemoryFile(), api, new FakeSessions(), TimeProvider.System, NullLogger<OfflineOutbox>.Instance);
		var logger = new RecordingLogger<QuickWater>();
		var water = new QuickWater(new FakeSessions(), outbox, new RecordingRestore(), new FakeLocalizer(), logger);
		var added = await water.AddAsync(WaterSource.Reminder, default);
		await water.SendAsync(default);
		Assert.Equal(QuickWater.DefaultAmountMl, added);
		Assert.Empty(api.Bodies.Skip(1));
		Assert.Contains(nameof(OperationCanceledException), Assert.Single(logger.Entries), StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a cancelled send stays cancelled for the caller.
	/// </summary>
	/// <returns>A task that completes when the test ran.</returns>
	[Fact]
	public async Task SendAsync_Cancelled_Throws()
	{
		using var source = new CancellationTokenSource();
		await source.CancelAsync();
		using var outbox = new OfflineOutbox(new MemoryFile(), new FakeApi(), new FakeSessions(), TimeProvider.System, NullLogger<OfflineOutbox>.Instance);
		var water = new QuickWater(new FakeSessions(), outbox, new RecordingRestore(), new FakeLocalizer(), NullLogger<QuickWater>.Instance);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => water.SendAsync(source.Token));
	}
	#endregion
}
