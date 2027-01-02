namespace Veyra.Application.Features.Activity.CreateGymRoutine;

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
/// Purpose     : Handles <see cref="CreateGymRoutineCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The routines.</param>
/// <param name="catalog">The exercise list.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class CreateGymRoutineCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IExerciseCatalog catalog,
	TimeProvider clock,
	IUnitOfWork unitOfWork)
	: ICommandHandler<CreateGymRoutineCommand, GymRoutineView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<GymRoutineView>> Handle(CreateGymRoutineCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<GymRoutineView>();
		}

		var created = GymRoutine.Create(context.AccountId, request.Content, clock.GetUtcNow());
		if (created.IsFailure)
		{
			return created.ForwardFailure<GymRoutineView>();
		}

		if (!request.Content.Exercises.All(exercise => catalog.Accepts(exercise.Code, exercise.Measure)))
		{
			return Result.Failure<GymRoutineView>(ActivityErrors.ExerciseUnknown);
		}

		var routines = await activity.ListRoutinesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (routines.Count >= GymRoutine.MaximumPerAccount)
		{
			return Result.Failure<GymRoutineView>(ActivityErrors.RoutineLimit);
		}

		activity.Add(created.Value);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<GymRoutineView>() : GymRoutineView.From(created.Value);
	}
	#endregion
}
