namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks one store for staff.
/// </summary>
/// <param name="Id">The store.</param>
public sealed record GetStoreRecordQuery(Guid Id) : IQuery<StoreView>;
