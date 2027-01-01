namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks staff's page of price observations.
/// </summary>
/// <param name="Status">The status wanted, or every status.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PageSize">The number of items on a page.</param>
public sealed record ListObservationsQuery(ObservationStatus? Status, int Page, int PageSize) : IQuery<PageResult<ObservationView>>;
