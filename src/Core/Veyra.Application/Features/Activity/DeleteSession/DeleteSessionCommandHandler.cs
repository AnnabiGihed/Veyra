namespace Veyra.Application.Features.Activity.DeleteSession;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Activity;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="DeleteSessionCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="activity">The sessions.</param>
/// <param name="deletedImports">Keeps a deleted import from coming back.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class DeleteSessionCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IActivityRepository activity,
	DeletedImports deletedImports,
	IUnitOfWork unitOfWork)
	: ICommandHandler<DeleteSessionCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Activity, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate;
		}

		var session = await activity.FindSessionAsync(context.AccountId, new ActivitySessionId(request.Id), cancellationToken).ConfigureAwait(false);
		if (session is null)
		{
			return Result.Failure(ActivityErrors.SessionNotFound, ResultExceptionType.NotFound);
		}

		activity.Remove(session);
		if (session.Source == MeasurementSource.HealthConnect)
		{
			deletedImports.Remember(context.AccountId, ImportedRecordKind.Workout, session.SourceId);
		}

		return await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	#endregion
}
