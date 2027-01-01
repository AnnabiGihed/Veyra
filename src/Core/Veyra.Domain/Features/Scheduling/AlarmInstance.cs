namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one alarm of a confirmed plan.
/// </summary>
public sealed class AlarmInstance
{
	#region Properties
	/// <summary>
	/// Gets the identifier of the row.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the identifier the phone registers; it survives revisions that keep the alarm.
	/// </summary>
	public Guid StableId { get; private set; }

	/// <summary>
	/// Gets the plan date.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the local wake time.
	/// </summary>
	public TimeOnly WakeLocal { get; private set; }

	/// <summary>
	/// Gets the zone of the local time.
	/// </summary>
	public string ZoneId { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the instant at which the alarm rings.
	/// </summary>
	public DateTimeOffset RingAtUtc { get; private set; }

	/// <summary>
	/// Gets the effect of a clock change.
	/// </summary>
	public ClockChange ClockChange { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmInstance"/> class for the persistence layer.
	/// </summary>
	private AlarmInstance()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AlarmInstance"/> class.
	/// </summary>
	/// <param name="day">A day with an alarm.</param>
	/// <param name="zoneId">The zone.</param>
	/// <param name="previous">The alarm of the earlier revision on the same date, or <see langword="null"/>.</param>
	internal AlarmInstance(DayPlan day, string zoneId, AlarmInstance? previous)
	{
		Id = Guid.CreateVersion7();
		Date = day.Date;
		WakeLocal = day.WakeLocal!.Value; // The plan adds only days with a wake time.
		RingAtUtc = day.WakeAtUtc!.Value; // Set together with the local wake time.
		ZoneId = zoneId;
		ClockChange = day.ClockChange;
		StableId = previous is not null && previous.RingAtUtc == RingAtUtc ? previous.StableId : Guid.CreateVersion7();
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Copies the alarm into another revision, keeping its stable identifier.
	/// </summary>
	/// <returns>The copy, as a new row.</returns>
	internal AlarmInstance Copy() => new()
	{
		Id = Guid.CreateVersion7(),
		StableId = StableId,
		Date = Date,
		WakeLocal = WakeLocal,
		ZoneId = ZoneId,
		RingAtUtc = RingAtUtc,
		ClockChange = ClockChange,
	};
	#endregion
}
