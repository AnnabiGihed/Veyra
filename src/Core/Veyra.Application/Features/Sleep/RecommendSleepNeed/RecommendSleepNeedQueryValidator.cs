namespace Veyra.Application.Features.Sleep.RecommendSleepNeed;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Refuses a <see cref="RecommendSleepNeedQuery"/> with an unknown age group before it is handled.
/// </summary>
public sealed class RecommendSleepNeedQueryValidator : AbstractValidator<RecommendSleepNeedQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="RecommendSleepNeedQueryValidator"/> class.
	/// </summary>
	public RecommendSleepNeedQueryValidator() => RuleFor(query => query.AgeGroup).IsInEnum();
	#endregion
}
