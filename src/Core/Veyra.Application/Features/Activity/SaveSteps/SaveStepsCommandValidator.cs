namespace Veyra.Application.Features.Activity.SaveSteps;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="SaveStepsCommand"/>.
/// </summary>
public sealed class SaveStepsCommandValidator : AbstractValidator<SaveStepsCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SaveStepsCommandValidator"/> class.
	/// </summary>
	public SaveStepsCommandValidator()
	{
		RuleFor(command => command.Source).IsInEnum();
	}
	#endregion
}
