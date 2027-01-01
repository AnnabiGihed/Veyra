namespace Veyra.Application.Features.Health.AnswerCheckIn;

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
/// Purpose     : Handles <see cref="AnswerCheckInCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The check-ins.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class AnswerCheckInCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<AnswerCheckInCommand, CheckInView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<CheckInView>> Handle(AnswerCheckInCommand request, CancellationToken cancellationToken)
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

		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var answered = checkIn.Answer(request.Topic, request.Outcome, request.PlannedOn, request.Notes, today);
		if (answered.IsFailure)
		{
			return answered.ForwardFailure<CheckInView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<CheckInView>() : CheckInView.From(checkIn, today);
	}
	#endregion
}
