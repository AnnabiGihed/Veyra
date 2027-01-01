namespace Veyra.Application.Features.Activity.EndPause;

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
/// Date        : 12-2026
/// Purpose     : Handles <see cref="EndPauseCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The pauses.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class EndPauseCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	IUnitOfWork unitOfWork)
	: ICommandHandler<EndPauseCommand, PauseView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<PauseView>> Handle(EndPauseCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<PauseView>();
		}

		var pauses = await activity.ListPausesAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var running = pauses.FirstOrDefault(pause => pause.To is null);
		if (running is null)
		{
			return Result.Failure<PauseView>(ActivityErrors.PauseNotFound, ResultExceptionType.NotFound);
		}

		var ended = running.End(request.LastDay);
		if (ended.IsFailure)
		{
			return ended.ForwardFailure<PauseView>();
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<PauseView>() : PauseView.From(running);
	}
	#endregion
}
