namespace Veyra.Application.Features.Shopping.Lines;

using FluentValidation;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="AddShoppingLineCommand"/>.
/// </summary>
public sealed class AddShoppingLineCommandValidator : AbstractValidator<AddShoppingLineCommand>
{
	#region Constants
	/// <summary>
	/// The stored decimals of an amount.
	/// </summary>
	private const int StoredDecimals = 3;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AddShoppingLineCommandValidator"/> class.
	/// </summary>
	public AddShoppingLineCommandValidator()
	{
		RuleFor(command => command.Unit).IsInEnum();
		RuleFor(command => command.Aisle).IsInEnum();
		RuleFor(command => command.Quantity)
			.Must(quantity => Math.Round(quantity, StoredDecimals) is > 0 and <= ShoppingList.MaximumQuantity)
			.WithMessage($"The quantity must be more than 0 and at most {ShoppingList.MaximumQuantity}.");
	}
	#endregion
}
