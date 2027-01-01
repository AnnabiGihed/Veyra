namespace Veyra.Application.Features.Scheduling.ListHolidays;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the Belgian legal holidays of a year.
/// </summary>
/// <param name="Year">The year.</param>
public sealed record ListHolidaysQuery(int Year) : IQuery<IReadOnlyList<PublicHoliday>>;
