namespace Veyra.Application.Features.Hydration.AddWater;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="AddWaterCommand"/>.
/// </summary>
public sealed class AddWaterCommandValidator : AbstractValidator<AddWaterCommand>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AddWaterCommandValidator"/> class.
	/// </summary>
	public AddWaterCommandValidator()
	{
		RuleFor(command => command.Drink.Source).IsInEnum();
	}
	#endregion
}
