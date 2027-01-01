namespace Veyra.Application.Features.Hydration.AddWater;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Operations;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="AddWaterCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="hydration">The drinks.</param>
/// <param name="replays">Applies the action once.</param>
/// <param name="calendar">The time zone.</param>
/// <param name="clock">The clock.</param>
public sealed class AddWaterCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHydrationRepository hydration,
	IReplayGuard replays,
	AccountCalendar calendar,
	TimeProvider clock)
	: ICommandHandler<AddWaterCommand, AddedWater>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<AddedWater>> Handle(AddWaterCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Hydration, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<AddedWater>();
		}

		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Drink);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => ApplyAsync(request.Drink, token), cancellationToken)
			.ConfigureAwait(false);
		return applied.IsSuccess ? new AddedWater(applied.Value) : applied.ForwardFailure<AddedWater>();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages the drink; the guard saves it.
	/// </summary>
	/// <param name="drink">The drink.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the drink, or why it was refused.</returns>
	private async Task<Result<Guid>> ApplyAsync(WaterDrink drink, CancellationToken cancellationToken)
	{
		var zone = await calendar.GetZoneAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(drink.ConsumedAtUtc, zone).DateTime);
		var created = WaterEntry.Create(context.AccountId, drink.ConsumedAtUtc, date, drink.AmountMl, drink.Source, clock.GetUtcNow());
		if (created.IsFailure)
		{
			return created.ForwardFailure<Guid>();
		}

		hydration.Add(created.Value);
		return created.Value.Id.Value;
	}
	#endregion
}
