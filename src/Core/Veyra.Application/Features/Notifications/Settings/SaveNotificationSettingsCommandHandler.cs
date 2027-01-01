namespace Veyra.Application.Features.Notifications.Settings;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveNotificationSettingsCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The reminder choices.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveNotificationSettingsCommandHandler(IAccountContext context, INotificationSettingsRepository settings, IUnitOfWork unitOfWork)
	: ICommandHandler<SaveNotificationSettingsCommand, NotificationSettingsView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<NotificationSettingsView>> Handle(SaveNotificationSettingsCommand request, CancellationToken cancellationToken)
	{
		var stored = await settings.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var target = stored ?? NotificationSettings.Create(context.AccountId);
		var updated = target.Update(request.Settings, request.ExpectedVersion);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<NotificationSettingsView>();
		}

		if (stored is null)
		{
			settings.Add(target);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<NotificationSettingsView>() : NotificationSettingsView.From(target.Details, target.Version);
	}
	#endregion
}
