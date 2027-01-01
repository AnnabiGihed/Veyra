namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Converts plan times to instants as ADR-0018 decides: a missing time becomes the first valid instant after
///               the gap and a repeated time the earlier instant.
/// </summary>
public static class LocalTimeResolver
{
	#region Public Methods
	/// <summary>
	/// Resolves a local wall-clock time.
	/// </summary>
	/// <param name="local">The wall-clock time.</param>
	/// <param name="zone">The zone of the plan.</param>
	/// <returns>The instant and the effect of a clock change.</returns>
	public static ResolvedTime Resolve(DateTime local, TimeZoneInfo zone)
	{
		ArgumentNullException.ThrowIfNull(zone);
		var wall = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
		if (zone.IsInvalidTime(wall))
		{
			return new ResolvedTime(ToInstant(FirstValidAfter(wall, zone), zone), ClockChange.Skipped);
		}

		if (zone.IsAmbiguousTime(wall))
		{
			// The larger offset gives the earlier instant.
			var offset = zone.GetAmbiguousTimeOffsets(wall).Max();
			return new ResolvedTime(new DateTimeOffset(wall, offset).ToUniversalTime(), ClockChange.Repeated);
		}

		return new ResolvedTime(ToInstant(wall, zone), ClockChange.None);
	}

	/// <summary>
	/// Gives the wall-clock time of an instant.
	/// </summary>
	/// <param name="instant">The instant.</param>
	/// <param name="zone">The zone.</param>
	/// <returns>The local time.</returns>
	public static DateTime ToLocal(DateTimeOffset instant, TimeZoneInfo zone) => TimeZoneInfo.ConvertTime(instant, zone).DateTime;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Converts a time that exists exactly once.
	/// </summary>
	/// <param name="wall">The wall-clock time.</param>
	/// <param name="zone">The zone.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset ToInstant(DateTime wall, TimeZoneInfo zone) => new DateTimeOffset(wall, zone.GetUtcOffset(wall)).ToUniversalTime();

	/// <summary>
	/// Steps minute by minute to the end of a gap.
	/// </summary>
	/// <param name="wall">A time inside the gap.</param>
	/// <param name="zone">The zone.</param>
	/// <returns>The first whole minute that exists.</returns>
	private static DateTime FirstValidAfter(DateTime wall, TimeZoneInfo zone)
	{
		var probe = new DateTime(wall.Year, wall.Month, wall.Day, wall.Hour, wall.Minute, 0, DateTimeKind.Unspecified);
		while (zone.IsInvalidTime(probe))
		{
			probe = probe.AddMinutes(1);
		}

		return probe;
	}
	#endregion
}
