namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Switches features on when their consent stands.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The feature choices and consents.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class EnableFeatureCommandHandler(IAccountContext context, IPrivacySettingsRepository settings, IUnitOfWork unitOfWork, TimeProvider clock)
	: ChangePrivacyCommandHandlerBase(context, settings, unitOfWork), ICommandHandler<EnableFeatureCommand, PrivacyOverview>
{
	#region Public Methods
	/// <inheritdoc />
	public Task<Result<PrivacyOverview>> Handle(EnableFeatureCommand request, CancellationToken cancellationToken) =>
		ApplyAsync(settings => settings.EnableFeature(request.Feature, clock.GetUtcNow()), null, cancellationToken);
	#endregion
}
