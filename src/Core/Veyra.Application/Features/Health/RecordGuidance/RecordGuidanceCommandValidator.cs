namespace Veyra.Application.Features.Health.RecordGuidance;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="RecordGuidanceCommand"/>.
/// </summary>
public sealed class RecordGuidanceCommandValidator : AbstractValidator<RecordGuidanceCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="RecordGuidanceCommandValidator"/> class.
	/// </summary>
	public RecordGuidanceCommandValidator()
	{
		RuleFor(command => command.Content.Kind).IsInEnum();
		RuleFor(command => command.Content.AvoidIngredientTags).NotNull();
	}
	#endregion
}
