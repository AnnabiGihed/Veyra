namespace Veyra.Shared.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the day's activity, plans activities, pauses them and logs sessions.
/// </summary>
public partial class Activity
{
	#region Private Helpers
	/// <summary>
	/// Tells whether a plan moves with the work hours, so that it has no time of its own.
	/// </summary>
	/// <param name="plan">The activity plan.</param>
	/// <returns>Whether the plan is set before or after work.</returns>
	private static bool IsTiedToWork(ActivityPlanView plan) =>
		plan.Slot.Anchor is ActivityAnchor.BeforeWork or ActivityAnchor.AfterWork;

	/// <summary>
	/// Describes a plan in the chosen language: the kind, the length in minutes and the moment of the day.
	/// </summary>
	/// <param name="plan">The activity plan.</param>
	/// <returns>The text on the plan's row.</returns>
	private string Describe(ActivityPlanView plan)
	{
		var slot = plan.Slot;
		var when = slot.Anchor == ActivityAnchor.AtTime && slot.Time is { } time ? Clock(time) : N(slot.Anchor);
		return $"{N(slot.Kind)}, {F("Common.Minutes", slot.Minutes)}, {when}";
	}
	#endregion
}
