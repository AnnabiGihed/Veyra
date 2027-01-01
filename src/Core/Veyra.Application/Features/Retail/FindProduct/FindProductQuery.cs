namespace Veyra.Application.Features.Retail.FindProduct;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the retail product with a barcode.
/// </summary>
/// <param name="Barcode">The barcode.</param>
public sealed record FindProductQuery(string Barcode) : IQuery<ProductView>;
