namespace Veyra.Application.Features.Health.SaveHealthProfile;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="SaveHealthProfileCommand"/>.
/// </summary>
public sealed class SaveHealthProfileCommandValidator : AbstractValidator<SaveHealthProfileCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SaveHealthProfileCommandValidator"/> class.
	/// </summary>
	public SaveHealthProfileCommandValidator()
	{
		RuleFor(command => command.Details.FormulaReference).IsInEnum();
		RuleFor(command => command.Details.ActivityLevel).IsInEnum();
		RuleFor(command => (int)command.Details.Concerns).InclusiveBetween(0, 127);
	}
	#endregion
}
