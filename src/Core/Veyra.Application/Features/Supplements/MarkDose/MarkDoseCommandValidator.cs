namespace Veyra.Application.Features.Supplements.MarkDose;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="MarkDoseCommand"/>.
/// </summary>
public sealed class MarkDoseCommandValidator : AbstractValidator<MarkDoseCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MarkDoseCommandValidator"/> class.
	/// </summary>
	public MarkDoseCommandValidator()
	{
		RuleFor(command => command.Status).IsInEnum();
	}
	#endregion
}
