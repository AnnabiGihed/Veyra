namespace Veyra.Application.Features.Health.GetWeightTrend;

using FluentValidation;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="GetWeightTrendQuery"/>.
/// </summary>
public sealed class GetWeightTrendQueryValidator : AbstractValidator<GetWeightTrendQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="GetWeightTrendQueryValidator"/> class.
	/// </summary>
	public GetWeightTrendQueryValidator()
	{
		RuleFor(query => query.To)
			.GreaterThanOrEqualTo(query => query.From)
			.LessThan(query => query.From.AddDays(DateRange.MaximumDays));
	}
	#endregion
}
