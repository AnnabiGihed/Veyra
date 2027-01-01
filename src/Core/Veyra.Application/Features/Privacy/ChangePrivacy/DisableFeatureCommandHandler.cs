namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Switches features off.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The feature choices and consents.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
/// <param name="closer">Closes the open proposals of what stops.</param>
public sealed class DisableFeatureCommandHandler(IAccountContext context, IPrivacySettingsRepository settings, IUnitOfWork unitOfWork, TimeProvider clock, ProposalCloser closer)
	: ChangePrivacyCommandHandlerBase(context, settings, unitOfWork), ICommandHandler<DisableFeatureCommand, PrivacyOverview>
{
	#region Public Methods
	/// <inheritdoc />
	public Task<Result<PrivacyOverview>> Handle(DisableFeatureCommand request, CancellationToken cancellationToken) =>
		ApplyAsync(
			settings =>
			{
				settings.DisableFeature(request.Feature, clock.GetUtcNow());
				return Result.Success();
			},
			closer,
			cancellationToken);
	#endregion
}
