namespace Veyra.Application.Features.Activity.GetExerciseList;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Handles <see cref="GetExerciseListQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="catalog">The exercise list.</param>
/// <param name="reader">The language of the account.</param>
public sealed class GetExerciseListQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IExerciseCatalog catalog,
	CatalogReader reader)
	: IQueryHandler<GetExerciseListQuery, ExerciseListView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ExerciseListView>> Handle(GetExerciseListQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ExerciseListView>();
		}

		var language = await reader.LanguageAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return new ExerciseListView(
			[.. catalog.Exercises.Select(exercise => new ExerciseView(exercise.Code, exercise.Name.For(language), exercise.Area, exercise.Measure))],
			[.. catalog.Workouts.Select(workout => new WorkoutView(workout.Code, workout.Name.For(language), workout.Exercises))]);
	}
	#endregion
}
