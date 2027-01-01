namespace Veyra.Web.Tests.Features.AccountDeletion;

using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Veyra.Web.Features.AccountDeletion;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that the first decision on an attempt counts, so that nobody reads "cancelled" about an account
///               that is deleted.
/// </summary>
public sealed class DeletionRunsTests : IDisposable
{
	#region Test Infrastructure
	/// <summary>
	/// The attempt that both decisions are about.
	/// </summary>
	private const string Attempt = "attempt";

	/// <summary>
	/// Keeps the decisions of one test.
	/// </summary>
	private readonly MemoryCache cache = new(new MemoryCacheOptions());

	/// <inheritdoc />
	public void Dispose() => cache.Dispose();
	#endregion

	#region Decision Tests
	/// <summary>
	/// Verifies that a cancellation made while the deletion is being sent is refused.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task TryCancel_WhileTheDeletionIsBeingSent_ReturnsFalse()
	{
		var runs = new DeletionRuns(cache);
		Task<bool>? cancellation = null;
		using var started = new ManualResetEventSlim();

		runs.TryRun(
			Attempt,
			() =>
			{
				cancellation = Task.Run(() =>
				{
					started.Set();
					return runs.TryCancel(Attempt, out _);
				});

				// The cancellation gets time to end here; a correct one waits until the deletion is remembered.
				started.Wait();
				((IAsyncResult)cancellation).AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(250));
				return Task.FromResult<HttpStatusCode?>(HttpStatusCode.NoContent);
			},
			out _);

		Assert.NotNull(cancellation);
		Assert.False(await cancellation);
	}

	/// <summary>
	/// Verifies that a cancelled attempt is never sent, also when the deletion was asked at almost the same moment.
	/// </summary>
	[Fact]
	public void TryRun_AfterACancellation_SendsNothing()
	{
		var runs = new DeletionRuns(cache);
		var deletions = 0;

		var isCancelled = runs.TryCancel(Attempt, out _);
		var isSent = runs.TryRun(
			Attempt,
			() =>
			{
				deletions++;
				return Task.FromResult<HttpStatusCode?>(HttpStatusCode.NoContent);
			},
			out _);

		Assert.True(isCancelled);
		Assert.False(isSent);
		Assert.Equal(0, deletions);
	}
	#endregion
}
