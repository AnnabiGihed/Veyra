namespace Veyra.Application.Features.HealthConnect.ImportHealthData;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ImportHealthDataCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="weightImporter">The weights.</param>
/// <param name="sleepImporter">The nights.</param>
/// <param name="activityImporter">The activities.</param>
/// <param name="stepImporter">The step counts.</param>
/// <param name="unitOfWork">Saves everything at once.</param>
public sealed class ImportHealthDataCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	WeightImporter weightImporter,
	SleepImporter sleepImporter,
	ActivityImporter activityImporter,
	StepImporter stepImporter,
	IUnitOfWork unitOfWork)
	: ICommandHandler<ImportHealthDataCommand, ImportTally>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ImportTally>> Handle(ImportHealthDataCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthConnect, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ImportTally>();
		}

		var account = context.AccountId;
		var batch = request.Batch;
		var tally = await StageAsync(VeyraFeature.HealthProfile, batch.Weights.Count, () => weightImporter.StageAsync(account, batch.Weights, cancellationToken), cancellationToken).ConfigureAwait(false);
		tally = tally.Plus(await StageAsync(VeyraFeature.Sleep, batch.Sleep.Count, () => sleepImporter.StageAsync(account, batch.Sleep, cancellationToken), cancellationToken).ConfigureAwait(false));
		tally = tally.Plus(await StageAsync(VeyraFeature.Activity, batch.Activities.Count, () => activityImporter.StageAsync(account, batch.Activities, cancellationToken), cancellationToken).ConfigureAwait(false));
		tally = tally.Plus(await StageAsync(VeyraFeature.Activity, batch.Steps.Count, () => stepImporter.StageAsync(account, batch.Steps, cancellationToken), cancellationToken).ConfigureAwait(false));
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<ImportTally>() : tally;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages one kind of record when its feature is on, and counts them as refused otherwise.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <param name="count">The number of records.</param>
	/// <param name="stageAsync">Stages the records.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tally.</returns>
	private async Task<ImportTally> StageAsync(VeyraFeature feature, int count, Func<Task<ImportTally>> stageAsync, CancellationToken cancellationToken)
	{
		var active = await featureGate.EnsureActiveAsync(context.AccountId, feature, cancellationToken).ConfigureAwait(false);
		return active.IsSuccess ? await stageAsync().ConfigureAwait(false) : new ImportTally(0, 0, count);
	}
	#endregion
}
