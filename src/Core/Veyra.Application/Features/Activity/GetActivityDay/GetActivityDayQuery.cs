namespace Veyra.Application.Features.Activity.GetActivityDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for one day of activity.
/// </summary>
/// <param name="Date">The day.</param>
public sealed record GetActivityDayQuery(
	DateOnly Date) : IQuery<ActivityDayView>;
