namespace Veyra.ViewModels.Device;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers alarms and reminders again from what the phone stores, for the events after which Android forgot
///               or refused them.
/// </summary>
/// <param name="sessions">Loads the session, which binds the cache to its account.</param>
/// <param name="book">Forgets that it was damaged once the alarms are registered again.</param>
/// <param name="cache">Holds the account's language.</param>
/// <param name="localizer">Words the notifications.</param>
/// <param name="alarms">Restores alarms.</param>
/// <param name="reminders">Restores reminders.</param>
public sealed class DeviceRestore(ISessionManager sessions, AlarmBook book, IReadCache cache, ILocalizer localizer, IAlarmCoordinator alarms, IReminderCoordinator reminders)
{
	#region Public Methods
	/// <summary>
	/// Applies the account's language, which only the app's screens would otherwise do.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the words match the account.</returns>
	public async Task ApplyLanguageAsync(CancellationToken cancellationToken)
	{
		// A process started by an alarm, a tap or a restart has no session yet, and the cache answers only its owner.
		if (sessions.State != SessionState.Demo)
		{
			await sessions.RestoreAsync(cancellationToken).ConfigureAwait(false);
		}

		var account = await cache.ReadAsync<AccountProfile>(Endpoints.Account().Path, cancellationToken).ConfigureAwait(false);
		if (account is not null)
		{
			localizer.Use(account.Language);
		}
	}

	/// <summary>
	/// Restores alarms first, because they matter most when Android gives little time.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when both are registered.</returns>
	public async Task RestoreAsync(CancellationToken cancellationToken)
	{
		await ApplyLanguageAsync(cancellationToken).ConfigureAwait(false);
		await alarms.RestoreAsync(cancellationToken).ConfigureAwait(false);
		book.MarkRestored();
		await reminders.RestoreAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
