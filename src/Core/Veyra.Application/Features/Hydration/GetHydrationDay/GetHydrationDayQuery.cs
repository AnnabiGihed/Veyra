namespace Veyra.Application.Features.Hydration.GetHydrationDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the water of one day.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="IsHot">Whether the person says the day is hot.</param>
public sealed record GetHydrationDayQuery(
	DateOnly Date,
	bool IsHot) : IQuery<HydrationDayView>;
