namespace Veyra.Application.Features.Supplements.CreateSupplement;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="CreateSupplementCommand"/>.
/// </summary>
public sealed class CreateSupplementCommandValidator : AbstractValidator<CreateSupplementCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="CreateSupplementCommandValidator"/> class.
	/// </summary>
	public CreateSupplementCommandValidator()
	{
		RuleFor(command => command.Details.Kind).IsInEnum();
		RuleFor(command => command.Details.Origin).IsInEnum();
		RuleFor(command => command.Details.Name).NotNull();
		RuleFor(command => command.Details.DoseText).NotNull();
		RuleFor(command => command.Details.Times).NotNull();
	}
	#endregion
}
