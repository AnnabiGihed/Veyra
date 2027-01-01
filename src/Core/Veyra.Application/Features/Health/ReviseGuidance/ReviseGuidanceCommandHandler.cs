namespace Veyra.Application.Features.Health.ReviseGuidance;

using Veyra.Application.Features.Catalog;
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
/// Purpose     : Handles <see cref="ReviseGuidanceCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="guidance">The guidance.</param>
/// <param name="calendar">The local date.</param>
/// <param name="catalog">Knows the ingredients that may be excluded one by one.</param>
/// <param name="unitOfWork">Saves the change.</param>
/// <param name="clock">The clock.</param>
public sealed class ReviseGuidanceCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IGuidanceRepository guidance,
	AccountCalendar calendar,
	CatalogReader catalog,
	IUnitOfWork unitOfWork,
	TimeProvider clock)
	: ICommandHandler<ReviseGuidanceCommand, GuidanceView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GuidanceView>> Handle(ReviseGuidanceCommand request, CancellationToken cancellationToken)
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

		if (record.Version != request.ExpectedVersion)
		{
			return Result.Failure<GuidanceView>(GuidanceErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var content = GuidanceVocabulary.Resolve(request.Content, [.. ingredients.Keys]);
		if (content.IsFailure)
		{
			return content.ForwardFailure<GuidanceView>();
		}

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var revised = record.Revise(content.Value, today, clock.GetUtcNow());
		if (revised.IsFailure)
		{
			return revised.ForwardFailure<GuidanceView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<GuidanceView>() : GuidanceView.From(record);
	}
	#endregion
}
