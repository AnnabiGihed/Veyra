namespace Veyra.Web.Features.AccountDeletion;

using System.Diagnostics.CodeAnalysis;
using System.Net;
using Microsoft.Extensions.Caching.Memory;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends the deletion of one attempt once and remembers its outcome as long as an attempt lasts, so that a
///               second post of the same attempt, as a double click makes, is not answered "expired" after the account was
///               deleted. The first decision on an attempt counts: a cancelled attempt is never sent. One instance of the
///               web host runs.
/// </summary>
/// <param name="cache">Keeps the decisions and forgets them. An attempt without a call was cancelled.</param>
public sealed class DeletionRuns(IMemoryCache cache)
{
	#region Fields
	/// <summary>
	/// Lets only the first of two posts that arrive together decide.
	/// </summary>
	private readonly Lock gate = new();
	#endregion

	#region Public Methods
	/// <summary>
	/// Sends the deletion of an attempt, unless it was sent or cancelled already.
	/// </summary>
	/// <param name="attempt">The identifier of the attempt.</param>
	/// <param name="delete">Sends the deletion.</param>
	/// <param name="call">
	/// The one call of this attempt, with the status of the API or <see langword="null"/> without an answer. It is
	/// <see langword="null"/> itself when the attempt was cancelled.
	/// </param>
	/// <returns><see langword="true"/> when the deletion was sent, now or earlier.</returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="delete"/> is <see langword="null"/>.</exception>
	public bool TryRun(string attempt, Func<Task<HttpStatusCode?>> delete, [NotNullWhen(true)] out Task<HttpStatusCode?>? call)
	{
		ArgumentNullException.ThrowIfNull(delete);
		lock (gate)
		{
			if (!cache.TryGetValue(KeyOf(attempt), out call))
			{
				call = cache.Set(KeyOf(attempt), delete(), DeletionAttempt.Lifetime);
			}

			return call is not null;
		}
	}

	/// <summary>
	/// Cancels an attempt, unless its deletion was sent already.
	/// </summary>
	/// <param name="attempt">The identifier of the attempt.</param>
	/// <param name="sent">The call that can no longer be cancelled, or <see langword="null"/>.</param>
	/// <returns><see langword="true"/> when nothing was sent and nothing will be.</returns>
	public bool TryCancel(string attempt, [NotNullWhen(false)] out Task<HttpStatusCode?>? sent)
	{
		lock (gate)
		{
			if (!cache.TryGetValue(KeyOf(attempt), out sent))
			{
				sent = cache.Set<Task<HttpStatusCode?>?>(KeyOf(attempt), null, DeletionAttempt.Lifetime);
			}

			return sent is null;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Names an attempt in the cache, apart from the entries of others.
	/// </summary>
	/// <param name="attempt">The identifier of the attempt.</param>
	/// <returns>The key.</returns>
	private static (string Owner, string Attempt) KeyOf(string attempt) => (nameof(DeletionRuns), attempt);
	#endregion
}
