namespace Veyra.Application.Features.Notifications.GetReminders;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="GetRemindersQuery"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="reminders">Plans the notifications.</param>
/// <param name="calendar">The local date.</param>
public sealed class GetRemindersQueryHandler(IAccountContext context, ReminderService reminders, AccountCalendar calendar)
	: IQueryHandler<GetRemindersQuery, ReminderScheduleView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ReminderScheduleView>> Handle(GetRemindersQuery request, CancellationToken cancellationToken)
	{
		var today = await calendar.TodayAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var last = today.AddDays(request.Days - 1);
		var plan = await reminders.PlanAsync(context.AccountId, today, last, cancellationToken).ConfigureAwait(false);
		return new ReminderScheduleView(today, last, plan.Reminders, plan.Dropped);
	}
	#endregion
}
