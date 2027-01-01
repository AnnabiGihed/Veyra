namespace Veyra.Application.Features.Activity.UpdateActivityPlan;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="UpdateActivityPlanCommand"/>.
/// </summary>
public sealed class UpdateActivityPlanCommandValidator : AbstractValidator<UpdateActivityPlanCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="UpdateActivityPlanCommandValidator"/> class.
	/// </summary>
	public UpdateActivityPlanCommandValidator()
	{
		RuleFor(command => command.Slot.Kind).IsInEnum();
		RuleFor(command => command.Slot.Anchor).IsInEnum();
		RuleFor(command => command.Slot.IndoorAlternative).IsInEnum();
	}
	#endregion
}
