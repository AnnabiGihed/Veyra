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
		Assert.Equal(new CoarsePosition(50.85, -4.35), await Location.GetCoarsePositionAsync(default));
	}

	/// <summary>
	/// Verifies that nothing is read without the permission.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_Refused_IsNullWithoutReading()
	{
		source.IsAllowed = false;
		source.Fix = new CoarsePosition(1, 2);
		Assert.Null(await Location.GetCoarsePositionAsync(default));
		Assert.Equal(0, source.Reads);
	}

	/// <summary>
	/// Verifies that a phone without a fix gives no position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_NoFix_IsNull() => Assert.Null(await Location.GetCoarsePositionAsync(default));

	/// <summary>
	/// Verifies that a failure of the platform gives no position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_PlatformFails_IsNull()
	{
		source.Failure = new InvalidOperationException("Refused.");
		Assert.Null(await Location.GetCoarsePositionAsync(default));
	}

	/// <summary>
	/// Verifies that the wait for a fix ends.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GetCoarsePositionAsync_NoAnswerInTime_IsNull()
	{
		source.IsSilent = true;
		var reading = Location.GetCoarsePositionAsync(default);
		clock.Advance(CoarseDeviceLocation.FixLimit);
		Assert.Null(await reading);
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
		#endregion
	}
	#endregion
}
