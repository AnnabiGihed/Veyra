namespace Veyra.Application.Features.Health.ReviseGuidance;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="ReviseGuidanceCommand"/>.
/// </summary>
public sealed class ReviseGuidanceCommandValidator : AbstractValidator<ReviseGuidanceCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ReviseGuidanceCommandValidator"/> class.
	/// </summary>
	public ReviseGuidanceCommandValidator()
	{
		RuleFor(command => command.Content.Kind).IsInEnum();
		RuleFor(command => command.Content.AvoidIngredientTags).NotNull();
	}
	#endregion
}
