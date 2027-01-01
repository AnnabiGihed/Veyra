namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds or changes a product and its mapping to an ingredient.
/// </summary>
/// <param name="Id">The product to change, or nothing to add one.</param>
/// <param name="Details">The product.</param>
/// <param name="ExpectedVersion">The version that was read; only for a change.</param>
public sealed record SaveProductCommand(Guid? Id, ProductDetails Details, int? ExpectedVersion) : ICommand<ProductView>;
