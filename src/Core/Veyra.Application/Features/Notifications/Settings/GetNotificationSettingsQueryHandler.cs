namespace Veyra.Application.Features.Notifications.Settings;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetNotificationSettingsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The reminder choices.</param>
public sealed class GetNotificationSettingsQueryHandler(IAccountContext context, INotificationSettingsRepository settings)
	: IQueryHandler<GetNotificationSettingsQuery, NotificationSettingsView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<NotificationSettingsView>> Handle(GetNotificationSettingsQuery request, CancellationToken cancellationToken)
	{
		var stored = await settings.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return NotificationSettingsView.From(stored?.Details ?? NotificationSettingsDetails.Default, stored?.Version ?? 0);
	}
	#endregion
}
