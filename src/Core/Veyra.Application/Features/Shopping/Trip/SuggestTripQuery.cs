namespace Veyra.Application.Features.Shopping.Trip;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks when to shop for a list.
/// </summary>
/// <param name="Id">The list.</param>
public sealed record SuggestTripQuery(Guid Id) : IQuery<TripSuggestion>;
