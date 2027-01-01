namespace Veyra.Application.Features.Scheduling.ListHolidays;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="ListHolidaysQuery"/> with unusable values before it is handled.
/// </summary>
public sealed class ListHolidaysQueryValidator : AbstractValidator<ListHolidaysQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ListHolidaysQueryValidator"/> class.
	/// </summary>
	public ListHolidaysQueryValidator()
	{
		RuleFor(query => query.Year).InclusiveBetween(2020, 2100);
	}
	#endregion
}
