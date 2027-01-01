namespace Veyra.Application.Features.Health.GetCheckIn;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetCheckInQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The check-ins.</param>
/// <param name="calendar">The local date.</param>
public sealed class GetCheckInQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles,
	AccountCalendar calendar)
	: IQueryHandler<GetCheckInQuery, CheckInView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<CheckInView>> Handle(GetCheckInQuery request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<CheckInView>();
		}

		var checkIn = await profiles.FindCheckInAsync(context.AccountId, cancellationToken).ConfigureAwait(false) ?? HealthCheckIn.Create(context.AccountId);
		return CheckInView.From(checkIn, await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false));
	}
	#endregion
}
