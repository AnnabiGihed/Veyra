namespace Veyra.Shared;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;
using Veyra.ViewModels.Synchronization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the root of the phone app: restores the session, then shows the welcome or the screens, and synchronizes.
/// </summary>
public sealed partial class VeyraApp : IDisposable
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts, in the chosen language.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets who is signed in, which decides between sign-in and the app.
	/// </summary>
	[Inject]
	private ISessionManager Sessions { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the calls to the server.
	/// </summary>
	[Inject]
	private IApiClient Api { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the answers kept for offline reading.
	/// </summary>
	[Inject]
	private IReadCache Cache { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets what brings the alarms and reminders of the phone up to date.
	/// </summary>
	[Inject]
	private IDeviceSynchronizer Synchronizer { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the phone's Back button.
	/// </summary>
	[Inject]
	private IBackButton BackButton { get; set; } = default!; // Set by the renderer before use.

	/// <summary>
	/// Gets or sets the registrations, from which the reset is taken when the host offers one.
	/// </summary>
	[Inject]
	private IServiceProvider Registrations { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Fields
	/// <summary>
	/// Cancelled when the component is disposed, so that nothing keeps working for a screen that is gone.
	/// </summary>
	private readonly CancellationTokenSource lifetime = new();

	/// <summary>
	/// The token of <see cref="lifetime"/>, which unlike its source stays usable after disposal.
	/// </summary>
	private CancellationToken untilDisposed;

	/// <summary>
	/// Tells whether the person asked for a reset and still has to confirm it, because a reset cannot be undone.
	/// </summary>
	private bool isConfirmingReset;

	/// <summary>
	/// Tells whether the last reset could not remove everything, so that the person knows to try again.
	/// </summary>
	private bool hasResetFailed;

	/// <summary>
	/// What removes everything Veyra keeps on this phone, or <see langword="null"/> on a host without a reset, which then
	/// offers none.
	/// </summary>
	private IDeviceReset? deviceReset;

	/// <summary>
	/// Tells whether the stored session was read.
	/// </summary>
	private bool isReady;

	/// <summary>
	/// Tells whether the protected storage of the phone failed on the last start, so that neither sign-in nor the app can be
	/// shown yet. Nothing is removed in that state, because the failure can pass.
	/// </summary>
	private bool isStorageUnreadable;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override Task OnInitializedAsync()
	{
		untilDisposed = lifetime.Token;
		Sessions.Changed += OnSessionChanged;
		deviceReset = Registrations.GetService<IDeviceReset>();
		return StartAsync();
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Follows a change of the session on the renderer's thread.
	/// </summary>
	/// <param name="sender">The session manager that raised the event; not used.</param>
	/// <param name="arguments">Empty; not used.</param>
	private void OnSessionChanged(object? sender, EventArgs arguments) => _ = InvokeAsync(FollowSessionAsync);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the stored session and language, then opens the account of a signed-in person. A failure of the storage is
	/// shown with a way to try again.
	/// </summary>
	/// <returns>A task that completes when the app or the failure is shown.</returns>
	private async Task StartAsync()
	{
		isStorageUnreadable = false;
		try
		{
			await Sessions.RestoreAsync(untilDisposed);
			var account = await Cache.ReadAsync<AccountProfile>(Endpoints.Account().Path, untilDisposed);
			if (account is not null)
			{
				Words.Use(account.Language);
			}
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
			isStorageUnreadable = true;
			return;
		}

		isReady = true;
		StateHasChanged();
		if (Sessions.State == SessionState.SignedIn)
		{
			await OpenAccountAsync();
		}
	}

	/// <summary>
	/// Removes what the phone keeps after the person confirmed it, then starts again. A failure is shown and the reset can
	/// be asked for again, because a second call continues where the first stopped.
	/// </summary>
	/// <returns>A task that completes when the app or the failure is shown.</returns>
	private async Task ResetAsync()
	{
		isConfirmingReset = false;
		hasResetFailed = false;
		if (deviceReset is null)
		{
			return;
		}

		try
		{
			// Not cancelled with the component: the person confirmed the removal, and it should not stop halfway.
			await deviceReset.ResetAsync(CancellationToken.None);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
			hasResetFailed = true;
			return;
		}

		await StartAsync();
	}

	/// <summary>
	/// Takes the account's language and home zone, then brings the phone and the server in line.
	/// </summary>
	/// <returns>A task that completes when both are done.</returns>
	private async Task OpenAccountAsync()
	{
		var result = await Api.SendAsync(Endpoints.Account(), untilDisposed);
		if (result.Value is { } account)
		{
			await Cache.WriteAsync(Endpoints.Account().Path, account, untilDisposed);
			Words.Use(account.Language);
		}

		await Synchronizer.SynchronizeAsync(untilDisposed);
	}

	/// <summary>
	/// Redraws with the new session state and, after a sign-in, opens the account. Nobody waits for this work, so a
	/// failure is handed to the renderer, which shows it like a failure of the component.
	/// </summary>
	/// <returns>A task that completes when the change was followed.</returns>
	private async Task FollowSessionAsync()
	{
		try
		{
			StateHasChanged();
			if (isReady && Sessions.State == SessionState.SignedIn)
			{
				await OpenAccountAsync();
			}
		}
		catch (OperationCanceledException) when (untilDisposed.IsCancellationRequested)
		{
			// The component is gone and so is the need for the account.
		}

		// The boundary of work started by an event: an exception left here would be lost.
		catch (Exception exception)
		{
			await DispatchExceptionAsync(exception);
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		Sessions.Changed -= OnSessionChanged;
		lifetime.Cancel();
		lifetime.Dispose();
	}
	#endregion
}
