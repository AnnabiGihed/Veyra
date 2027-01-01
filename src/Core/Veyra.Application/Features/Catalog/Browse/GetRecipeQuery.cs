namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one recipe.
/// </summary>
/// <param name="Id">The recipe.</param>
public sealed record GetRecipeQuery(Guid Id) : IQuery<RecipeView>;
