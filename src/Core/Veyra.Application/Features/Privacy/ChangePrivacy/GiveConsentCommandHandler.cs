namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records consent for the current text.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The feature choices and consents.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class GiveConsentCommandHandler(IAccountContext context, IPrivacySettingsRepository settings, IUnitOfWork unitOfWork, TimeProvider clock)
	: ChangePrivacyCommandHandlerBase(context, settings, unitOfWork), ICommandHandler<GiveConsentCommand, PrivacyOverview>
{
	#region Public Methods
	/// <inheritdoc />
	public Task<Result<PrivacyOverview>> Handle(GiveConsentCommand request, CancellationToken cancellationToken) =>
		ApplyAsync(settings => settings.GiveConsent(request.Purpose, request.TextVersion, clock.GetUtcNow()), null, cancellationToken);
	#endregion
}
