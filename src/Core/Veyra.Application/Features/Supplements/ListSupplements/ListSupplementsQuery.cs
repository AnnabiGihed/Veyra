namespace Veyra.Application.Features.Supplements.ListSupplements;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the items in use.
/// </summary>
public sealed record ListSupplementsQuery : IQuery<IReadOnlyList<SupplementView>>;
