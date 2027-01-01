namespace Veyra.ViewModels.Tests.Platform;

using Veyra.ViewModels.Platform;
using Xunit;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that one answering provider is enough, whatever the others do.
/// </summary>
public sealed class FirstPositionTests
{
	#region Static Instances
	/// <summary>
	/// The position the answering provider gives.
	/// </summary>
	private static readonly CoarsePosition Position = new(50.85, 4.35);
	#endregion

	#region Position Tests
	/// <summary>
	/// Verifies that a provider that stays silent does not hold up the one that answers, and is stopped after it.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FindAsync_FirstProviderSilent_TakesTheOtherAndStopsIt()
	{
		var stopped = CancellationToken.None;

		var found = await FirstPosition.FindAsync(
			[
				async token =>
				{
					stopped = token;
					await Task.Delay(Timeout.InfiniteTimeSpan, token).ConfigureAwait(false);
					return null;
				},
				_ => Task.FromResult<CoarsePosition?>(Position),
			],
			default);

		Assert.Equal(Position, found);
		Assert.True(stopped.IsCancellationRequested);
	}

	/// <summary>
	/// Verifies that a provider without a position or with a refusal leaves the search to the others.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FindAsync_OthersEmptyOrRefused_TakesTheLaterAnswer()
	{
		var answer = new TaskCompletionSource<CoarsePosition?>();
		var search = FirstPosition.FindAsync(
			[
				_ => Task.FromResult<CoarsePosition?>(null),
				_ => Task.FromException<CoarsePosition?>(new InvalidOperationException("Refused.")),
				_ => answer.Task,
			],
			default);
		Assert.False(search.IsCompleted);

		answer.SetResult(Position);

		Assert.Equal(Position, await search);
	}

	/// <summary>
	/// Verifies that the search ends when every provider ended without a position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FindAsync_NoneAnswers_IsNothing() =>
		Assert.Null(await FirstPosition.FindAsync([_ => Task.FromResult<CoarsePosition?>(null)], default));

	/// <summary>
	/// Verifies that the end of the wait is passed on, so that the caller can turn to the last known position.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FindAsync_Cancelled_Throws()
	{
		using var cancellation = new CancellationTokenSource();
		var search = FirstPosition.FindAsync(
			[
				async token =>
				{
					await Task.Delay(Timeout.InfiniteTimeSpan, token).ConfigureAwait(false);
					return null;
				},
			],
			cancellation.Token);

		await cancellation.CancelAsync();

		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => search);
	}
	#endregion
}
