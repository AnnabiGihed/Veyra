namespace Veyra.Application.Features.Catalog.Lookup;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for a prefilled own food for a barcode. Nothing is stored or published.
/// </summary>
/// <param name="Barcode">The barcode.</param>
public sealed record PrefillFoodQuery(string Barcode) : IQuery<FoodDetails>;
