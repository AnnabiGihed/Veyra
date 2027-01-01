namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows offline state and waiting actions on every screen, and sends them after a reconnect.
/// </summary>
public partial class StatusBanner
{
	#region Injected Services
	/// <summary>
	/// Gets or sets whether the phone has a network, to show the offline warning.
	/// </summary>
	[Inject]
	private IConnectivity Connectivity { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the changes waiting to be sent.
	/// </summary>
	[Inject]
	private IOfflineOutbox Outbox { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override Task OnInitializedAsync()
	{
		Connectivity.Changed += OnConnectivityChanged;
		Outbox.Changed += OnQueueChanged;
		return base.OnInitializedAsync();
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override void Dispose(bool isDisposing)
	{
		if (isDisposing)
		{
			Connectivity.Changed -= OnConnectivityChanged;
			Outbox.Changed -= OnQueueChanged;
		}

		base.Dispose(isDisposing);
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Sends the waiting actions when the network returns; when it is lost, only reads their state again.
	/// </summary>
	/// <param name="sender">The network monitor that raised the event; not used.</param>
	/// <param name="arguments">Empty; not used.</param>
	private void OnConnectivityChanged(object? sender, EventArgs arguments) =>
		_ = InvokeAsync(() => Connectivity.IsOnline ? Model.RetryNowAsync(Cancel) : Model.LoadAsync(Cancel));

	/// <summary>
	/// Reads the queue again, so that the banner counts what is still waiting or was refused.
	/// </summary>
	/// <param name="sender">The queue that changed; not used.</param>
	/// <param name="arguments">Empty; not used.</param>
	private void OnQueueChanged(object? sender, EventArgs arguments) => _ = InvokeAsync(() => Model.LoadAsync(Cancel));
	#endregion

	#region Private Helpers
	/// <summary>
	/// Explains why a queued change was not sent.
	/// </summary>
	/// <param name="code">The error code the server or the queue gave, or <see langword="null"/>.</param>
	/// <returns>Why the queued change was not sent, in the person's language.</returns>
	private string Reason(string? code)
	{
		var key = $"Error.{code}";
		var text = T(key);
		return string.Equals(text, key, StringComparison.Ordinal) ? F("Status.Refused", code) : text;
	}
	#endregion
}
