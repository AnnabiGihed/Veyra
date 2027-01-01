namespace Veyra.Application.Features.Scheduling.ListDayOverrides;

using FluentValidation;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="ListDayOverridesQuery"/> with unusable values before it is handled.
/// </summary>
public sealed class ListDayOverridesQueryValidator : AbstractValidator<ListDayOverridesQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ListDayOverridesQueryValidator"/> class.
	/// </summary>
	public ListDayOverridesQueryValidator()
	{
		RuleFor(query => query.To).GreaterThanOrEqualTo(query => query.From);
		RuleFor(query => query.To.DayNumber - query.From.DayNumber).LessThan(DateRange.MaximumDays).WithName("Range");
	}
	#endregion
}
