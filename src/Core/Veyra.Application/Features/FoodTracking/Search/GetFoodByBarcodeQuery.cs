namespace Veyra.Application.Features.FoodTracking.Search;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Looks a barcode up.
/// </summary>
/// <param name="Barcode">The code.</param>
public sealed record GetFoodByBarcodeQuery(string Barcode) : IQuery<FoodItemView>;
