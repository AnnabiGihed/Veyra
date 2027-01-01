namespace Veyra.Application.Features.Hydration.GetHydrationWeek;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="GetHydrationWeekQuery"/>.
/// </summary>
public sealed class GetHydrationWeekQueryValidator : AbstractValidator<GetHydrationWeekQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GetHydrationWeekQueryValidator"/> class.
	/// </summary>
	public GetHydrationWeekQueryValidator()
	{
		RuleFor(query => query.Monday.DayOfWeek).Equal(DayOfWeek.Monday);
	}
	#endregion
}
