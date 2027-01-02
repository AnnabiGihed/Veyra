namespace Veyra.Application.Features.Activity.UpdateGymRoutine;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Handles <see cref="UpdateGymRoutineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The routines.</param>
/// <param name="catalog">The exercise list.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class UpdateGymRoutineCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IExerciseCatalog catalog,
	TimeProvider clock,
	IUnitOfWork unitOfWork)
	: ICommandHandler<UpdateGymRoutineCommand, GymRoutineView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GymRoutineView>> Handle(UpdateGymRoutineCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<GymRoutineView>();
		}

		var routine = await activity.FindRoutineAsync(context.AccountId, new GymRoutineId(request.Id), cancellationToken).ConfigureAwait(false);
		if (routine is null)
		{
			return Result.Failure<GymRoutineView>(ActivityErrors.RoutineNotFound, ResultExceptionType.NotFound);
		}

		if (routine.Version != request.ExpectedVersion)
		{
			return Result.Failure<GymRoutineView>(ActivityErrors.RoutineVersionMismatch, ResultExceptionType.Conflict);
		}

		var updated = routine.Update(request.Content, clock.GetUtcNow());
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<GymRoutineView>();
		}

		if (!request.Content.Exercises.All(exercise => catalog.Accepts(exercise.Code, exercise.Measure)))
		{
			return Result.Failure<GymRoutineView>(ActivityErrors.ExerciseUnknown);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<GymRoutineView>() : GymRoutineView.From(routine);
	}
	#endregion
}
