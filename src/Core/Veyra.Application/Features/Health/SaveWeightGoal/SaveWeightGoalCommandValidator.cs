namespace Veyra.Application.Features.Health.SaveWeightGoal;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="SaveWeightGoalCommand"/>.
/// </summary>
public sealed class SaveWeightGoalCommandValidator : AbstractValidator<SaveWeightGoalCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SaveWeightGoalCommandValidator"/> class.
	/// </summary>
	public SaveWeightGoalCommandValidator()
	{
		RuleFor(command => command.Kind).IsInEnum();
	}
	#endregion
}
