namespace Veyra.Application.Features.Scheduling.PreviewRunningLate;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Previews the rest of a morning for a person who runs late. Nothing is stored.
/// </summary>
/// <param name="Date">The plan date.</param>
/// <param name="MinutesLate">How far behind the person is.</param>
public sealed record PreviewRunningLateQuery(DateOnly Date, int MinutesLate) : IQuery<LateMorning>;
