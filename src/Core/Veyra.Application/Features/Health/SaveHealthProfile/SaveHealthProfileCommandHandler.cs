namespace Veyra.Application.Features.Health.SaveHealthProfile;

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
/// Purpose     : Handles <see cref="SaveHealthProfileCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="review">Withdraws targets the new profile rules out.</param>
/// <param name="calendar">The local date.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveHealthProfileCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHealthProfileRepository profiles,
	TargetEligibilityReview review,
	AccountCalendar calendar,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveHealthProfileCommand, HealthProfileView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<HealthProfileView>> Handle(SaveHealthProfileCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthProfile, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<HealthProfileView>();
		}

		var profile = await profiles.FindProfileAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (request.ExpectedVersion != (profile?.Version ?? 0))
		{
			return Result.Failure<HealthProfileView>(HealthProfileErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var target = profile ?? HealthProfile.Create(context.AccountId);
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var updated = target.Update(request.Details, today);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<HealthProfileView>();
		}

		if (profile is null)
		{
			profiles.Add(target);
		}

		await review.ReviewAsync(context.AccountId, new HealthChange(target), cancellationToken).ConfigureAwait(false);
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<HealthProfileView>() : HealthProfileView.From(target);
	}
	#endregion

}
