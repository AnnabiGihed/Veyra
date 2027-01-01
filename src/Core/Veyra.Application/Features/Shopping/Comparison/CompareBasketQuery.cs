namespace Veyra.Application.Features.Shopping.Comparison;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks what the preferred stores charge for a list.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="Channel">The channel; the preferred one when empty.</param>
public sealed record CompareBasketQuery(Guid Id, SalesChannel? Channel) : IQuery<BasketComparison>;
