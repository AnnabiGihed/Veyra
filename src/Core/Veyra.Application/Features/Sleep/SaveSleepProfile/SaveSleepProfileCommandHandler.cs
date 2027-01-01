namespace Veyra.Application.Features.Sleep.SaveSleepProfile;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveSleepProfileCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="profiles">The sleep profiles.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveSleepProfileCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISleepProfileRepository profiles,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveSleepProfileCommand, SleepProfileView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SleepProfileView>> Handle(SaveSleepProfileCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<SleepProfileView>(gate.Error, gate.ResultExceptionType);
		}

		var profile = await profiles.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (request.ExpectedVersion != (profile?.Version ?? 0))
		{
			return Result.Failure<SleepProfileView>(SleepProfileErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var target = profile ?? SleepProfile.Create(context.AccountId);
		var updated = target.Update(request.Settings);
		if (updated.IsFailure)
		{
			return Result.Failure<SleepProfileView>(updated.Error, updated.ResultExceptionType);
		}

		if (profile is null)
		{
			profiles.Add(target);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? Result.Failure<SleepProfileView>(saved.Error, saved.ResultExceptionType) : SleepProfileView.From(target);
	}
	#endregion
}
