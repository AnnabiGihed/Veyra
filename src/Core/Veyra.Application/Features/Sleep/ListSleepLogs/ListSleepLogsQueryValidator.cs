namespace Veyra.Application.Features.Sleep.ListSleepLogs;

using FluentValidation;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="ListSleepLogsQuery"/> with unusable values before it is handled.
/// </summary>
public sealed class ListSleepLogsQueryValidator : AbstractValidator<ListSleepLogsQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ListSleepLogsQueryValidator"/> class.
	/// </summary>
	public ListSleepLogsQueryValidator()
	{
		RuleFor(query => query.To).GreaterThanOrEqualTo(query => query.From);
		RuleFor(query => query.To.DayNumber - query.From.DayNumber).LessThan(DateRange.MaximumDays).WithName("Range");
	}
	#endregion
}
