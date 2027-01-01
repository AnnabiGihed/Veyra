namespace Veyra.Application.Features.Today;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the overview of one day.
/// </summary>
/// <param name="Date">The date, or null for today in the home zone.</param>
public sealed record GetTodayQuery(DateOnly? Date) : IQuery<TodayView>;
