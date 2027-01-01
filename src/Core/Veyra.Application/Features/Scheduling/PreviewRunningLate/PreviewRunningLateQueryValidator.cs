namespace Veyra.Application.Features.Scheduling.PreviewRunningLate;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses a <see cref="PreviewRunningLateQuery"/> with unusable values before it is handled.
/// </summary>
public sealed class PreviewRunningLateQueryValidator : AbstractValidator<PreviewRunningLateQuery>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PreviewRunningLateQueryValidator"/> class.
	/// </summary>
	public PreviewRunningLateQueryValidator()
	{
		RuleFor(query => query.MinutesLate).InclusiveBetween(1, 240);
	}
	#endregion
}
