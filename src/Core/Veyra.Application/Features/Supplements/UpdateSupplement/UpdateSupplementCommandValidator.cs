namespace Veyra.Application.Features.Supplements.UpdateSupplement;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="UpdateSupplementCommand"/>.
/// </summary>
public sealed class UpdateSupplementCommandValidator : AbstractValidator<UpdateSupplementCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="UpdateSupplementCommandValidator"/> class.
	/// </summary>
	public UpdateSupplementCommandValidator()
	{
		RuleFor(command => command.Details.Kind).IsInEnum();
		RuleFor(command => command.Details.Origin).IsInEnum();
		RuleFor(command => command.Details.Name).NotNull();
		RuleFor(command => command.Details.DoseText).NotNull();
		RuleFor(command => command.Details.Times).NotNull();
	}
	#endregion
}
