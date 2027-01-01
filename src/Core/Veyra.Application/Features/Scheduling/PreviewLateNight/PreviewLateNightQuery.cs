namespace Veyra.Application.Features.Scheduling.PreviewLateNight;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Previews the sleep lost by going to bed at a moment. The alarm stays.
/// </summary>
/// <param name="At">The moment of going to bed.</param>
public sealed record PreviewLateNightQuery(DateTimeOffset At) : IQuery<LateNight>;
