namespace Veyra.Application.Features.Activity.CreateActivityPlan;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="CreateActivityPlanCommand"/>.
/// </summary>
public sealed class CreateActivityPlanCommandValidator : AbstractValidator<CreateActivityPlanCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="CreateActivityPlanCommandValidator"/> class.
	/// </summary>
	public CreateActivityPlanCommandValidator()
	{
		RuleFor(command => command.Slot.Kind).IsInEnum();
		RuleFor(command => command.Slot.Anchor).IsInEnum();
		RuleFor(command => command.Slot.IndoorAlternative).IsInEnum();
	}
	#endregion
}
