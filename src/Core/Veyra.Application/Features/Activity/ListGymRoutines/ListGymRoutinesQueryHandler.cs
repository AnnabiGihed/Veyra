namespace Veyra.Application.Features.Activity.ListGymRoutines;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Handles <see cref="ListGymRoutinesQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The routines.</param>
public sealed class ListGymRoutinesQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity)
	: IQueryHandler<ListGymRoutinesQuery, IReadOnlyList<GymRoutineView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<GymRoutineView>>> Handle(ListGymRoutinesQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<GymRoutineView>>();
		}

		var routines = await activity.ListRoutinesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		return routines.Select(GymRoutineView.From).ToList();
	}
	#endregion
}
