namespace Veyra.Application.Features.Sleep.GetSleepWeek;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="GetSleepWeekQuery"/> with unusable values before it is handled.
/// </summary>
public sealed class GetSleepWeekQueryValidator : AbstractValidator<GetSleepWeekQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GetSleepWeekQueryValidator"/> class.
	/// </summary>
	public GetSleepWeekQueryValidator()
	{
		RuleFor(query => query.Monday.DayOfWeek).Equal(DayOfWeek.Monday).WithName("Monday");
		RuleFor(query => query.Monday.Year).InclusiveBetween(2020, 2100).WithName("Monday");
	}
	#endregion
}
