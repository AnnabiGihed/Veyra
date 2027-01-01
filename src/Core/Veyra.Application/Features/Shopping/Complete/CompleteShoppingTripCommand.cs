namespace Veyra.Application.Features.Shopping.Complete;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ends a trip as shopped.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
/// <param name="ActualTotalEur">The amount paid.</param>
/// <param name="IsAddedToPantry">Whether the bought lines go to the pantry.</param>
public sealed record CompleteShoppingTripCommand(Guid Id, int ExpectedVersion, decimal? ActualTotalEur, bool IsAddedToPantry)
	: ICommand<ShoppingListView>;
