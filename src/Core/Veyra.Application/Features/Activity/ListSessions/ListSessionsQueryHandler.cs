namespace Veyra.Application.Features.Activity.ListSessions;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ListSessionsQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The sessions.</param>
/// <param name="estimator">The visibility of estimates.</param>
public sealed class ListSessionsQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	ActivityEstimator estimator)
	: IQueryHandler<ListSessionsQuery, IReadOnlyList<SessionView>>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<IReadOnlyList<SessionView>>> Handle(ListSessionsQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<IReadOnlyList<SessionView>>();
		}

		var sessions = await activity.ListSessionsAsync(context.AccountId, request.From, request.To, cancellationToken).ConfigureAwait(false);
		var policy = estimator.Visible();
		return sessions.Select(session => SessionView.From(session, policy)).ToList();
	}
	#endregion
}
