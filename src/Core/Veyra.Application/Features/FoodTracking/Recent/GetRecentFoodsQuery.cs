namespace Veyra.Application.Features.FoodTracking.Recent;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists what was logged lately, each food once.
/// </summary>
public sealed record GetRecentFoodsQuery : IQuery<IReadOnlyList<FoodEntryView>>;
