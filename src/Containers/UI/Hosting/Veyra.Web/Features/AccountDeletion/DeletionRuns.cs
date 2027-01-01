namespace Veyra.Web.Features.AccountDeletion;

using System.Net;
using Microsoft.Extensions.Caching.Memory;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends the deletion of one attempt once and remembers its outcome as long as an attempt lasts, so that a
///               second post of the same attempt, as a double click makes, is not answered "expired" after the account was
///               deleted. One instance of the web host runs.
/// </summary>
/// <param name="cache">Keeps the outcomes and forgets them.</param>
public sealed class DeletionRuns(IMemoryCache cache)
{
	#region Fields
	/// <summary>
	/// Lets only one of two posts that arrive together send the deletion.
	/// </summary>
	private readonly Lock gate = new();
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the deletion that an attempt already sent.
	/// </summary>
	/// <param name="attempt">The identifier of the attempt.</param>
	/// <returns>The running or finished call, or <see langword="null"/> when nothing was sent.</returns>
	public Task<HttpStatusCode?>? Find(string attempt) => cache.Get<Task<HttpStatusCode?>>((nameof(DeletionRuns), attempt));

	/// <summary>
	/// Sends the deletion of an attempt unless it was sent already.
	/// </summary>
	/// <param name="attempt">The identifier of the attempt.</param>
	/// <param name="delete">Sends the deletion.</param>
	/// <returns>The one call of this attempt: the status of the API, or <see langword="null"/> without an answer.</returns>
	public Task<HttpStatusCode?> RunOnceAsync(string attempt, Func<Task<HttpStatusCode?>> delete)
	{
		ArgumentNullException.ThrowIfNull(delete);
		lock (gate)
		{
			return Find(attempt) ?? cache.Set((nameof(DeletionRuns), attempt), delete(), DeletionAttempt.Lifetime);
		}
	}
	#endregion
}
