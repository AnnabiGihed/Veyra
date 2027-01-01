namespace Veyra.Application.Features.Health.SaveCheckInPreference;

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
/// Purpose     : Handles <see cref="SaveCheckInPreferenceCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The check-ins.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveCheckInPreferenceCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveCheckInPreferenceCommand, CheckInView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<CheckInView>> Handle(SaveCheckInPreferenceCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<CheckInView>();
		}

		var checkIn = await profiles.FindCheckInAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (checkIn is null)
		{
			checkIn = HealthCheckIn.Create(context.AccountId);
			profiles.Add(checkIn);
		}

		var changed = checkIn.SavePreference(request.IsEnabled, request.IntervalMonths, request.Topics);
		if (changed.IsFailure)
		{
			return changed.ForwardFailure<CheckInView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure
			? saved.ForwardFailure<CheckInView>()
			: CheckInView.From(checkIn, await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false));
	}
	#endregion
}
