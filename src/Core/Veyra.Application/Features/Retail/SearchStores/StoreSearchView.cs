namespace Veyra.Application.Features.Retail.SearchStores;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the stores a search returns and says when it left some out, so that the person can refine it.
/// </summary>
/// <param name="Stores">The first matching stores, in the order of the search.</param>
/// <param name="HasMore">Whether more stores match than are listed.</param>
public sealed record StoreSearchView(IReadOnlyList<StoreView> Stores, bool HasMore);
