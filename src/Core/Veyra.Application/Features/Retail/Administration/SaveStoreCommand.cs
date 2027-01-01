namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds or changes a store.
/// </summary>
/// <param name="Id">The store to change, or nothing to add one.</param>
/// <param name="Details">The store.</param>
/// <param name="ExpectedVersion">The version that was read; only for a change.</param>
public sealed record SaveStoreCommand(Guid? Id, StoreDetails Details, int? ExpectedVersion) : ICommand<StoreView>;
