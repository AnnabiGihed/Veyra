namespace Veyra.Application.Features.FoodTracking.CopyDay;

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
/// Purpose     : Handles the copy of a day, once however often the phone sends it; the answer is every entry of the target
///               day.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="entries">The entries.</param>
/// <param name="replays">Applies a retried action once.</param>
/// <param name="calendar">Tells which day it is for the person.</param>
/// <param name="clock">The clock.</param>
public sealed class CopyFoodDayCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IFoodEntryRepository entries,
	IReplayGuard replays,
	AccountCalendar calendar,
	TimeProvider clock)
	: ICommandHandler<CopyFoodDayCommand, CopiedDayView>
{
	#region Constants
	/// <summary>
	/// How far a device clock may run ahead.
	/// </summary>
	private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(5);
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<CopiedDayView>> Handle(CopyFoodDayCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.FoodTracking, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<CopiedDayView>();
		}

		var operation = ReplayableOperation.Create(request.OperationId, request.RecordedAtUtc, request.Copy);
		var applied = await replays
			.ApplyOnceAsync(context.AccountId, operation, token => CopyAsync(request, token), cancellationToken)
			.ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return applied.ForwardFailure<CopiedDayView>();
		}

		var day = await entries.ListAsync(context.AccountId, request.Copy.Date, request.Copy.Date, cancellationToken).ConfigureAwait(false);
		var (_, skipped) = await SourceAsync(request, cancellationToken).ConfigureAwait(false);
		return new CopiedDayView([.. day.Select(FoodEntryView.From)], skipped);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Stages a copy of every chosen entry at the same time of day.
	/// </summary>
	/// <param name="request">What to copy and when it was asked.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the first copy, or why nothing was copied.</returns>
	private async Task<Result<Guid>> CopyAsync(CopyFoodDayCommand request, CancellationToken cancellationToken)
	{
		var copy = request.Copy;
		if (copy.Date > await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false))
		{
			return Result.Failure<Guid>(FoodEntryErrors.InFuture);
		}

		var (source, skipped) = await SourceAsync(request, cancellationToken).ConfigureAwait(false);
		List<FoodEntry> copies = [];
		foreach (var entry in source)
		{
			var consumption = entry.Consumption with { Date = copy.Date, ConsumedAtUtc = Moved(entry, copy) };
			var created = FoodEntry.Create(context.AccountId, entry.Snapshot, consumption);
			if (created.IsFailure)
			{
				return created.ForwardFailure<Guid>();
			}

			copies.Add(created.Value);
		}

		if (copies.Count == 0 && skipped == 0)
		{
			return Result.Failure<Guid>(FoodEntryErrors.NothingToCopy, ResultExceptionType.NotFound);
		}

		copies.ForEach(entries.Add);

		// The receipt only has to prove that the copy was applied; nothing reads this identifier.
		return request.OperationId;
	}

	/// <summary>
	/// Gives the time of a meal on the target day.
	/// </summary>
	/// <param name="entry">The meal copied.</param>
	/// <param name="copy">What is copied where.</param>
	/// <returns>The moment on the target day.</returns>
	private static DateTimeOffset Moved(FoodEntry entry, DayCopy copy) =>
		entry.ConsumedAtUtc.AddDays(copy.Date.DayNumber - SourceDay(copy).DayNumber);

	/// <summary>
	/// Names the day that is copied, the day before the target unless another is given.
	/// </summary>
	/// <param name="copy">What is copied where.</param>
	/// <returns>The source day.</returns>
	private static DateOnly SourceDay(DayCopy copy) => copy.From ?? copy.Date.AddDays(-1);

	/// <summary>
	/// Reads the meals to copy and counts those left out because, on the target day, their time had not come.
	/// </summary>
	/// <param name="request">What to copy and when it was asked.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The meals to copy and the number left out.</returns>
	private async Task<(IReadOnlyList<FoodEntry> Entries, int Skipped)> SourceAsync(CopyFoodDayCommand request, CancellationToken cancellationToken)
	{
		var copy = request.Copy;
		var from = SourceDay(copy);
		var found = await entries.ListAsync(context.AccountId, from, from, cancellationToken).ConfigureAwait(false);
		var wanted = found.Where(entry => copy.Meal is null || entry.Consumption.Meal == copy.Meal).ToList();

		// The moment the person asked decides, so that a repeated submission counts the same meals.
		var now = clock.GetUtcNow();
		var asked = request.RecordedAtUtc < now ? request.RecordedAtUtc : now;
		var eaten = wanted.Where(entry => Moved(entry, copy) <= asked + ClockSkew).ToList();
		return (eaten, wanted.Count - eaten.Count);
	}
	#endregion
}
