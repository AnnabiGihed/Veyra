namespace Veyra.Application.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives one water reminder of a day.
/// </summary>
/// <param name="AtUtc">The instant.</param>
/// <param name="Time">The local time of day.</param>
/// <param name="IsSettled">Whether the target is reached or something was drunk shortly before.</param>
public sealed record WaterSlot(DateTimeOffset AtUtc, TimeOnly Time, bool IsSettled);
