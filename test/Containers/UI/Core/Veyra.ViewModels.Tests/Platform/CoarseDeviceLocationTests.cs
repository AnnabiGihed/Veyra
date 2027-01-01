namespace Veyra.ViewModels.Tests.Platform;

using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Platform;
using Xunit;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the one coarse position the phone gives, without a phone.
/// </summary>
public sealed class CoarseDeviceLocationTests
{
	#region Test Infrastructure
	/// <summary>
	/// The phone.
	/// </summary>
	private readonly Source source = new();

	/// <summary>
	/// The time.
	/// </summary>
	private readonly FakeTimeProvider clock = new();

	/// <summary>
	/// Gets the location under test.
	/// </summary>
	private CoarseDeviceLocation Location => new(source, clock);
	#endregion

	#region Position Tests
	/// <summary>
	/// Verifies that only about a kilometre of precision leaves the phone.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_Fix_IsRounded()
	{
		source.Fix = new CoarsePosition(50.846732, -4.352417);
		Assert.Equal(LocationReading.At(new CoarsePosition(50.85, -4.35)), await Location.GetCoarsePositionAsync(default));
	}

	/// <summary>
	/// Verifies that nothing is read without the permission.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_Refused_SaysSoWithoutReading()
	{
		source.IsAllowed = false;
		source.Fix = new CoarsePosition(1, 2);
		Assert.Equal(LocationProblem.NotAllowed, (await Location.GetCoarsePositionAsync(default)).Problem);
		Assert.Equal(0, source.Reads);
	}

	/// <summary>
	/// Verifies that a phone whose location is off is not asked for a position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_SwitchedOff_SaysSoWithoutReading()
	{
		source.IsSwitchedOn = false;
		Assert.Equal(LocationProblem.SwitchedOff, (await Location.GetCoarsePositionAsync(default)).Problem);
		Assert.Equal(0, source.Reads);
	}

	/// <summary>
	/// Verifies that a phone without a fix gives no position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_NoFix_IsNotFound() =>
		Assert.Equal(LocationProblem.NotFound, (await Location.GetCoarsePositionAsync(default)).Problem);

	/// <summary>
	/// Verifies that a failure of the platform gives no position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_PlatformFails_IsNotFound()
	{
		source.Failure = new InvalidOperationException("Refused.");
		Assert.Equal(LocationProblem.NotFound, (await Location.GetCoarsePositionAsync(default)).Problem);
	}

	/// <summary>
	/// Verifies that the wait for a fix ends.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_NoAnswerInTime_IsNotFound()
	{
		source.IsSilent = true;
		var reading = Location.GetCoarsePositionAsync(default);
		clock.Advance(CoarseDeviceLocation.FixLimit);
		Assert.Equal(LocationProblem.NotFound, (await reading).Problem);
	}

	/// <summary>
	/// Verifies that the last known position helps when no new one comes, rounded as well.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_NoAnswerButRecentPosition_UsesIt()
	{
		source.IsSilent = true;
		source.Recent = new CoarsePosition(50.846732, 4.352417);
		var reading = Location.GetCoarsePositionAsync(default);
		clock.Advance(CoarseDeviceLocation.FixLimit);
		Assert.Equal(new CoarsePosition(50.85, 4.35), (await reading).Position);
	}

	/// <summary>
	/// Verifies that a fresh known position is used at once, because Android may give no new one within ten minutes.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_FreshPositionKnown_UsesItWithoutReading()
	{
		source.Recent = new CoarsePosition(50.846732, 4.352417);
		source.RecentAge = TimeSpan.FromMinutes(10);
		Assert.Equal(new CoarsePosition(50.85, 4.35), (await Location.GetCoarsePositionAsync(default)).Position);
		Assert.Equal(0, source.Reads);
	}

	/// <summary>
	/// Verifies that a position of days ago is not taken for the current one.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_OnlyOldPositionKnown_IsNotFound()
	{
		source.Recent = new CoarsePosition(50.846732, 4.352417);
		source.RecentAge = TimeSpan.FromDays(2);
		Assert.Equal(LocationProblem.NotFound, (await Location.GetCoarsePositionAsync(default)).Problem);
	}

	/// <summary>
	/// Verifies that a cancellation by the caller is passed on.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_Cancelled_Throws()
	{
		source.IsSilent = true;
		using var cancellation = new CancellationTokenSource();
		var reading = Location.GetCoarsePositionAsync(cancellation.Token);
		await cancellation.CancelAsync();
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => reading);
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Is a phone that answers as the test says.
	/// </summary>
	private sealed class Source : IPositionSource
	{
		#region Properties
		/// <summary>
		/// Gets or sets a value indicating whether the permission is given.
		/// </summary>
		public bool IsAllowed { get; set; } = true;

		/// <summary>
		/// Gets or sets a value indicating whether no answer ever comes.
		/// </summary>
		public bool IsSilent { get; set; }

		/// <summary>
		/// Gets or sets the answer.
		/// </summary>
		public CoarsePosition? Fix { get; set; }

		/// <summary>
		/// Gets or sets the last known position.
		/// </summary>
		public CoarsePosition? Recent { get; set; }

		/// <summary>
		/// Gets or sets the age of the last known position.
		/// </summary>
		public TimeSpan RecentAge { get; set; } = TimeSpan.FromHours(1);

		/// <summary>
		/// Gets or sets what reading throws.
		/// </summary>
		public Exception? Failure { get; set; }

		/// <summary>
		/// Gets how often the position was read.
		/// </summary>
		public int Reads { get; private set; }
		#endregion

		#region IPositionSource Implementation
		/// <inheritdoc />
		public bool IsSwitchedOn { get; set; } = true;

		/// <inheritdoc />
		public Task<bool> RequestPermissionAsync(CancellationToken cancellationToken) => Task.FromResult(IsAllowed);

		/// <inheritdoc />
		public async Task<CoarsePosition?> ReadAsync(CancellationToken cancellationToken)
		{
			Reads++;
			if (IsSilent)
			{
				await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
			}

			return Failure is null ? Fix : throw Failure;
		}

		/// <inheritdoc />
		public CoarsePosition? FindRecent(TimeSpan maximumAge) => RecentAge <= maximumAge ? Recent : null;

		/// <inheritdoc />
		public Task OpenSettingsAsync(LocationProblem problem, CancellationToken cancellationToken) => Task.CompletedTask;
		#endregion
	}
	#endregion
}
