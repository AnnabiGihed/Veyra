namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a shopping list.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Revision">The revision of the content.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Status">The state of the trip.</param>
/// <param name="ActualTotalEur">The amount paid.</param>
/// <param name="Lines">The lines.</param>
public sealed record ShoppingListView(
	Guid Id,
	DateOnly From,
	DateOnly To,
	int Revision,
	int Version,
	ShoppingListStatus Status,
	decimal? ActualTotalEur,
	IReadOnlyList<ShoppingLineView> Lines);
