namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks every position provider of a phone at once and takes the first position. One provider alone is not
///               enough: indoors only the network may answer, and without a network only GPS does.
/// </summary>
public static class FirstPosition
{
	#region Public Methods
	/// <summary>
	/// Starts all attempts and stops the others as soon as one gives a position.
	/// </summary>
	/// <param name="attempts">One attempt for each provider; it stops when its token is cancelled.</param>
	/// <param name="cancellationToken">A token to stop waiting.</param>
	/// <returns>The first position, or <see langword="null"/> when every provider ended without one.</returns>
	/// <exception cref="ArgumentNullException">The attempts are missing.</exception>
	public static async Task<CoarsePosition?> FindAsync(
		IEnumerable<Func<CancellationToken, Task<CoarsePosition?>>> attempts,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(attempts);
		using var others = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		var running = attempts.Select(attempt => attempt(others.Token)).ToList();
		try
		{
			while (running.Count > 0)
			{
				var ended = await Task.WhenAny(running).ConfigureAwait(false);
				_ = running.Remove(ended);
				if (await AnswerOfAsync(ended).ConfigureAwait(false) is { } position)
				{
					return position;
				}
			}

			return null;
		}
		finally
		{
			await others.CancelAsync().ConfigureAwait(false);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads what an attempt found. A provider that refuses must not end the search, because another may still answer.
	/// </summary>
	/// <param name="attempt">The attempt that ended.</param>
	/// <returns>The position, or <see langword="null"/> when the provider found none or refused.</returns>
	private static async Task<CoarsePosition?> AnswerOfAsync(Task<CoarsePosition?> attempt)
	{
		try
		{
			return await attempt.ConfigureAwait(false);
		}
		catch (InvalidOperationException)
		{
			return null;
		}
	}
	#endregion
}
