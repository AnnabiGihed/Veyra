namespace Veyra.Application.Features.Activity.SaveSteps;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveStepsCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The counts.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveStepsCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveStepsCommand, StepsView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<StepsView>> Handle(SaveStepsCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<StepsView>();
		}

		if (request.Source == MeasurementSource.HealthConnect)
		{
			var import = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthConnect, cancellationToken).ConfigureAwait(false);
			if (import.IsFailure)
			{
				return import.ForwardFailure<StepsView>();
			}
		}

		var stored = await activity.ListStepsAsync(context.AccountId, request.Date, cancellationToken).ConfigureAwait(false);
		var count = stored.FirstOrDefault(candidate => candidate.Source == request.Source);
		var isNew = count is null;
		count ??= DailySteps.Create(context.AccountId, request.Date, request.Source);
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var recorded = count.Record(request.Steps, request.SourceId, today);
		if (recorded.IsFailure)
		{
			return recorded.ForwardFailure<StepsView>();
		}

		if (isNew)
		{
			activity.Add(count);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<StepsView>() : new StepsView(count.Date, count.Steps, count.Source);
	}
	#endregion
}
