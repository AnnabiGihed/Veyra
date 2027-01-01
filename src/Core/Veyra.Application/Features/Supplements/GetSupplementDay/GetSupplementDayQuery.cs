namespace Veyra.Application.Features.Supplements.GetSupplementDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the doses of a day.
/// </summary>
/// <param name="Date">The day.</param>
public sealed record GetSupplementDayQuery(
	DateOnly Date) : IQuery<IReadOnlyList<PlannedDoseView>>;
