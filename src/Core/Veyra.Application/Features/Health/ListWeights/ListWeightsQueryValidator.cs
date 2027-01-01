namespace Veyra.Application.Features.Health.ListWeights;

using FluentValidation;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="ListWeightsQuery"/>.
/// </summary>
public sealed class ListWeightsQueryValidator : AbstractValidator<ListWeightsQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ListWeightsQueryValidator"/> class.
	/// </summary>
	public ListWeightsQueryValidator()
	{
		RuleFor(query => query.To)
			.GreaterThanOrEqualTo(query => query.From)
			.LessThan(query => query.From.AddDays(DateRange.MaximumDays));
	}
	#endregion
}
