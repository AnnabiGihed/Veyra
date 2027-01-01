namespace Veyra.Application.Features.FoodTracking.Search;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Searches the foods and recipes a person may log.
/// </summary>
/// <param name="Term">At least two characters.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The most entries of each kind.</param>
public sealed record SearchFoodsQuery(string Term, int Page, int PageSize) : IQuery<FoodSearchView>;
