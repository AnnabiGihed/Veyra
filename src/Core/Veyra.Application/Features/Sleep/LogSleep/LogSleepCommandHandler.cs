namespace Veyra.Application.Features.Sleep.LogSleep;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="LogSleepCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Stops work for a feature that is off.</param>
/// <param name="logs">The logged nights.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="deletedImports">Keeps a deleted import from coming back.</param>
/// <param name="replays">The guard against repeated submissions.</param>
public sealed class LogSleepCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	ISleepLogRepository logs,
	IAccountRepository accounts,
	DeletedImports deletedImports,
	IReplayGuard replays)
	: ICommandHandler<LogSleepCommand, SleepLogView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<SleepLogView>> Handle(LogSleepCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Sleep, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return Result.Failure<SleepLogView>(gate.Error, gate.ResultExceptionType);
		}

		var night = request.Night;
		if (night.Source == SleepSource.HealthConnect)
		{
			var import = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.HealthConnect, cancellationToken).ConfigureAwait(false);
			if (import.IsFailure)
			{
				return Result.Failure<SleepLogView>(import.Error, import.ResultExceptionType);
			}

			if (await deletedImports.ContainsAsync(context.AccountId, ImportedRecordKind.Sleep, night.SourceId, cancellationToken).ConfigureAwait(false))
			{
				return Result.Failure<SleepLogView>(HealthImportErrors.RecordDeleted, ResultExceptionType.Conflict);
			}
		}

		if (night.SourceId is { } sourceId
			&& await logs.FindBySourceAsync(context.AccountId, sourceId, cancellationToken).ConfigureAwait(false) is { } imported)
		{
			return SleepLogView.From(imported);
		}

		return await ApplyOnceAsync(request, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records the night unless the operation was applied before, and reads it back.
	/// </summary>
	/// <param name="request">The command.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored night.</returns>
	private async Task<Result<SleepLogView>> ApplyOnceAsync(LogSleepCommand request, CancellationToken cancellationToken)
	{
		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Night);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => RecordAsync(request.Night, token), cancellationToken)
			.ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<SleepLogView>();
		}

		var log = await logs.FindAsync(context.AccountId, new SleepLogId(applied.Value), cancellationToken).ConfigureAwait(false);
		return log is null
			? Result.Failure<SleepLogView>(SleepLogErrors.NotFound, ResultExceptionType.NotFound)
			: SleepLogView.From(log);
	}

	/// <summary>
	/// Stages the night for the replay guard to save.
	/// </summary>
	/// <param name="night">The night.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the staged night.</returns>
	private async Task<Result<Guid>> RecordAsync(SleptNight night, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (account is null)
		{
			return Result.Failure<Guid>(AccountErrors.NotFound, ResultExceptionType.NotFound);
		}

		var zone = TimeZoneInfo.FindSystemTimeZoneById(account.TimeZoneId);
		var date = DateOnly.FromDateTime(LocalTimeResolver.ToLocal(night.WokeAtUtc, zone));
		var created = SleepLog.Create(
			context.AccountId,
			new SleepEntry(date, night.BedAtUtc, night.WokeAtUtc, night.Source, night.SourceId, night.Quality));
		if (created.IsFailure)
		{
			return created.ForwardFailure<Guid>();
		}

		if (night.Source == SleepSource.Manual
			&& await logs.HasManualAsync(context.AccountId, date, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<Guid>(SleepLogErrors.DateTaken, ResultExceptionType.Conflict);
		}

		logs.Add(created.Value);
		return created.Value.Id.Value;
	}
	#endregion
}
