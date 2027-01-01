namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the values of one weekly activity while it is edited.
/// </summary>
public sealed class ActivityPlanForm
{
	#region Properties
	/// <summary>
	/// Gets the plan being changed, or null for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public int Version { get; private init; }

	/// <summary>
	/// Gets or sets the day of the week the activity repeats on.
	/// </summary>
	public DayOfWeek Weekday { get; set; } = DayOfWeek.Monday;

	/// <summary>
	/// Gets or sets what the activity is planned against.
	/// </summary>
	public ActivityAnchor Anchor { get; set; } = ActivityAnchor.AtTime;

	/// <summary>
	/// Gets or sets the clock time, used when the plan is at a time.
	/// </summary>
	public TimeOnly? Time { get; set; }

	/// <summary>
	/// Gets or sets the sport or movement.
	/// </summary>
	public ActivityKind Kind { get; set; } = ActivityKind.Walk;

	/// <summary>
	/// Gets or sets how long the activity lasts, in minutes.
	/// </summary>
	public int? Minutes { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether it is done outdoors.
	/// </summary>
	public bool IsOutdoor { get; set; }

	/// <summary>
	/// Gets or sets what to do indoors in bad weather.
	/// </summary>
	public ActivityKind? IndoorAlternative { get; set; }

	/// <summary>
	/// Gets or sets the minutes needed to get ready.
	/// </summary>
	public int PreparationMinutes { get; set; }

	/// <summary>
	/// Gets or sets the minutes of travel to get there and back.
	/// </summary>
	public int TravelMinutes { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Takes the values of a saved plan.
	/// </summary>
	/// <param name="plan">The saved weekly plan.</param>
	/// <returns>A form filled with the plan, which saving replaces.</returns>
	public static ActivityPlanForm From(ActivityPlanView plan)
	{
		ArgumentNullException.ThrowIfNull(plan);
		var slot = plan.Slot;
		return new ActivityPlanForm
		{
			Id = plan.Id,
			Version = plan.Version,
			Weekday = slot.Weekday,
			Anchor = slot.Anchor,
			Time = slot.Time,
			Kind = slot.Kind,
			Minutes = slot.Minutes,
			IsOutdoor = slot.IsOutdoor,
			IndoorAlternative = slot.IndoorAlternative,
			PreparationMinutes = slot.PreparationMinutes,
			TravelMinutes = slot.TravelMinutes,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Tells whether the duration and, for a plan at a clock time, the time were filled in.
	/// </summary>
	/// <returns><see langword="true"/> when nothing is missing.</returns>
	public bool IsComplete() => Minutes is not null && (Anchor != ActivityAnchor.AtTime || Time is not null);

	/// <summary>
	/// Builds the values the server takes.
	/// </summary>
	/// <returns>What the server stores for this weekly activity.</returns>
	/// <exception cref="InvalidOperationException">The duration was not filled in.</exception>
	public ActivitySlotRequest ToRequest() => new(
		Weekday,
		Anchor,
		Anchor == ActivityAnchor.AtTime ? Time : null,
		Kind,
		Minutes ?? throw new InvalidOperationException("The duration was not filled in."),
		IsOutdoor,
		IsOutdoor ? IndoorAlternative : null,
		PreparationMinutes,
		TravelMinutes);
	#endregion
}
