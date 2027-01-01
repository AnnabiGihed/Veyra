namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the banner that shows being offline, waiting actions and actions that need a decision.
/// </summary>
/// <param name="services">The shared services.</param>
/// <param name="connectivity">Tells whether there is a network.</param>
/// <param name="synchronizer">Sends what waits after a reconnect or on request.</param>
public sealed class StatusViewModel(ScreenServices services, IConnectivity connectivity, IDeviceSynchronizer synchronizer)
	: ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the queue, or null before it was read.
	/// </summary>
	public QueueSnapshot? Queue { get; private set; }

	/// <summary>
	/// Gets a value indicating whether there is no network.
	/// </summary>
	public bool IsOffline => !IsDemo && !connectivity.IsOnline;

	/// <summary>
	/// Gets the actions that need a decision.
	/// </summary>
	/// <returns>The queued changes the server refused or that expired, which only the person can resolve.</returns>
	public IReadOnlyList<OfflineAction> Attention() =>
		Queue?.Actions.Where(action => action.State == OfflineActionState.NeedsAttention).ToList() ?? [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Sends what waits now.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the run ends.</returns>
	public async Task RetryNowAsync(CancellationToken cancellationToken)
	{
		await Services.Outbox.ReplayNowAsync(cancellationToken).ConfigureAwait(false);
		await synchronizer.SynchronizeAsync(cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Sends again an action that needed attention.
	/// </summary>
	/// <param name="id">The action.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the banner is up to date.</returns>
	public async Task RetryAsync(Guid id, CancellationToken cancellationToken)
	{
		await Services.Outbox.RetryAsync(id, cancellationToken).ConfigureAwait(false);
		await RetryNowAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Gives up on an action.
	/// </summary>
	/// <param name="id">The action.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the banner is up to date.</returns>
	public async Task DiscardAsync(Guid id, CancellationToken cancellationToken)
	{
		await Services.Outbox.DiscardAsync(id, cancellationToken).ConfigureAwait(false);
		await LoadAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken) =>
		Queue = await Services.Outbox.ReadAsync(cancellationToken).ConfigureAwait(false);
	#endregion
}
