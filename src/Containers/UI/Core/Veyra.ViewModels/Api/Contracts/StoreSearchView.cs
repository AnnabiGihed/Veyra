namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the shops a search returned and whether it left some out.
/// </summary>
/// <param name="Stores">The first matching shops.</param>
/// <param name="HasMore">Whether more shops match than are listed.</param>
public sealed record StoreSearchView(IReadOnlyList<StoreView> Stores, bool HasMore);
