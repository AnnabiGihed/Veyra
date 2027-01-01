namespace Veyra.Application.Features.Today;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Notifications;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetTodayQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">Leaves out the modules that are off.</param>
/// <param name="sources">The modules.</param>
/// <param name="reminders">Plans the notifications.</param>
/// <param name="calendar">The local date.</param>
public sealed class GetTodayQueryHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IEnumerable<ITodaySource> sources,
	ReminderService reminders,
	AccountCalendar calendar)
	: IQueryHandler<GetTodayQuery, TodayView>
{
	#region Constants
	/// <summary>
	/// The most days before today that can be read.
	/// </summary>
	public const int MaximumDaysBack = 366;

	/// <summary>
	/// The most days after today that can be read; the longest reminder window.
	/// </summary>
	public const int MaximumDaysAhead = 14;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<TodayView>> Handle(GetTodayQuery request, CancellationToken cancellationToken)
	{
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var view = new TodayView(request.Date ?? today);
		var offset = view.Date.DayNumber - today.DayNumber;
		if (offset is < -MaximumDaysBack or > MaximumDaysAhead)
		{
			return Result.Failure<TodayView>(TodayErrors.DateOutOfRange, ResultExceptionType.ValidationError);
		}

		foreach (var source in sources)
		{
			var active = await featureGate.EnsureActiveAsync(context.AccountId, source.Feature, cancellationToken).ConfigureAwait(false);
			if (active.IsFailure)
			{
				continue;
			}

			var added = await source.AddAsync(view, cancellationToken).ConfigureAwait(false);
			if (added.IsFailure)
			{
				return added;
			}

			view = added.Value;
		}

		if (view.Date < today)
		{
			return view;
		}

		var plan = await reminders.PlanAsync(context.AccountId, view.Date, view.Date, cancellationToken).ConfigureAwait(false);
		return view with { NextReminder = plan.Reminders.Count > 0 ? plan.Reminders[0] : null };
	}
	#endregion
}
