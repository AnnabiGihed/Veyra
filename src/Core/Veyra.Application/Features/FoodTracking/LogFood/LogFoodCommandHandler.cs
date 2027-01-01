namespace Veyra.Application.Features.FoodTracking.LogFood;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the logging of food, once however often the phone sends it.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
/// <param name="snapshots">Freezes what was eaten.</param>
/// <param name="calendar">The time zone.</param>
/// <param name="replays">Applies a retried action once.</param>
/// <param name="clock">The clock.</param>
public sealed class LogFoodCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodEntryRepository entries,
	FoodSnapshotReader snapshots,
	AccountCalendar calendar,
	IReplayGuard replays,
	TimeProvider clock)
	: ICommandHandler<LogFoodCommand, FoodEntryView>
{
	#region Constants
	/// <summary>
	/// How far a phone clock may run ahead.
	/// </summary>
	private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(5);
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<FoodEntryView>> Handle(LogFoodCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodEntryView>();
		}

		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Food);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => RecordAsync(request.Food, token), cancellationToken)
			.ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<FoodEntryView>();
		}

		var entry = await entries.FindAsync(context.AccountId, new FoodEntryId(applied.Value), cancellationToken).ConfigureAwait(false);
		return entry is null
			? Result.Failure<FoodEntryView>(FoodEntryErrors.NotFound, ResultExceptionType.NotFound)
			: FoodEntryView.From(entry);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages the entry for the replay guard to save.
	/// </summary>
	/// <param name="food">What was eaten.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the entry, or the failure.</returns>
	private async Task<Result<Guid>> RecordAsync(LoggedFood food, CancellationToken cancellationToken)
	{
		if (food.ConsumedAtUtc > clock.GetUtcNow() + ClockSkew)
		{
			return Result.Failure<Guid>(FoodEntryErrors.InFuture);
		}

		var snapshot = await snapshots.ReadAsync(context.AccountId, food, cancellationToken).ConfigureAwait(false);
		if (snapshot.IsFailure)
		{
			return snapshot.ForwardFailure<Guid>();
		}

		var zone = await calendar.GetZoneAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(food.ConsumedAtUtc, zone).DateTime);
		var consumption = new Consumption(date, food.ConsumedAtUtc.ToUniversalTime(), food.Meal, food.Quantity);
		var created = FoodEntry.Create(context.AccountId, snapshot.Value, consumption);
		if (created.IsFailure)
		{
			return created.ForwardFailure<Guid>();
		}

		entries.Add(created.Value);
		return created.Value.Id.Value;
	}
	#endregion
}
