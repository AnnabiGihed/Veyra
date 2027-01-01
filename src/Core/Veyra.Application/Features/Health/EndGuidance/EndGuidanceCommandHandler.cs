namespace Veyra.Application.Features.Health.EndGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="EndGuidanceCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="guidance">The guidance.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class EndGuidanceCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IGuidanceRepository guidance,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<EndGuidanceCommand, GuidanceView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GuidanceView>> Handle(EndGuidanceCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.ProfessionalGuidance, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<GuidanceView>();
		}

		var record = await guidance.FindAsync(context.AccountId, new ProfessionalGuidanceId(request.Id), cancellationToken).ConfigureAwait(false);
		if (record is null)
		{
			return Result.Failure<GuidanceView>(GuidanceErrors.NotFound, ResultExceptionType.NotFound);
		}

		var ended = record.End(clock.GetUtcNow());
		if (ended.IsFailure)
		{
			return ended.ForwardFailure<GuidanceView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<GuidanceView>() : GuidanceView.From(record);
	}
	#endregion
}
