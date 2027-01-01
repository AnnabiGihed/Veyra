namespace Veyra.ViewModels.Offline;

using Veyra.ViewModels.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records writes on the phone and sends them in order when the server can be reached.
/// </summary>
public interface IOfflineOutbox
{
	#region Events
	/// <summary>
	/// Raised when the content of the queue changed.
	/// </summary>
	event EventHandler? Changed;
	#endregion

	#region Methods
	/// <summary>
	/// Records an action with a new operation identifier and the current instant.
	/// </summary>
	/// <typeparam name="T">The answer type of the call.</typeparam>
	/// <param name="kind">What it does.</param>
	/// <param name="label">What the person sees.</param>
	/// <param name="build">Creates the call from the operation identifier and the recording instant.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was recorded.</returns>
	Task<EnqueueOutcome> EnqueueAsync<T>(OfflineActionKind kind, string label, Func<Guid, DateTimeOffset, ApiRequest<T>> build, CancellationToken cancellationToken);

	/// <summary>
	/// Stores an action whose identifier and content were fixed before, so that storing it again after a crash changes
	/// nothing.
	/// </summary>
	/// <typeparam name="T">The answer of the request.</typeparam>
	/// <param name="kind">The kind of action.</param>
	/// <param name="label">The name shown while it waits.</param>
	/// <param name="operationId">The identifier that the body of the request carries.</param>
	/// <param name="recordedAtUtc">When the person did it.</param>
	/// <param name="request">The request to send.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether it was stored; an action that is already stored counts as accepted.</returns>
	Task<EnqueueOutcome> EnqueueAsync<T>(
		OfflineActionKind kind,
		string label,
		Guid operationId,
		DateTimeOffset recordedAtUtc,
		ApiRequest<T> request,
		CancellationToken cancellationToken);

	/// <summary>
	/// Reads the queue, marking expired actions first.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The queue of the signed-in account.</returns>
	Task<QueueSnapshot> ReadAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Sends waiting actions in order until one fails for a passing reason or the session ends. An action that failed
	/// before is only sent once its retry delay ended.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>How many the server accepted.</returns>
	Task<int> ReplayAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Sends waiting actions like <see cref="ReplayAsync"/>, but without waiting for a retry delay, because the person
	/// asked for it.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>How many the server accepted.</returns>
	Task<int> ReplayNowAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Queues an action that needs attention once more; an expired one stays.
	/// </summary>
	/// <param name="operationId">The action.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the file is updated.</returns>
	Task RetryAsync(Guid operationId, CancellationToken cancellationToken);

	/// <summary>
	/// Removes an action the person gives up on.
	/// </summary>
	/// <param name="operationId">The action.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the file is updated.</returns>
	Task DiscardAsync(Guid operationId, CancellationToken cancellationToken);
	#endregion
}
