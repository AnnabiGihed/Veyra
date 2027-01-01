namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows alarm problems and missed alarms on the screens where someone will see them.
/// </summary>
public partial class AlarmNotices
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the report of the last synchronization.
	/// </summary>
	[Parameter]
	public AlarmReport? Report { get; set; }

	/// <summary>
	/// Gets or sets the warnings to show, or null for all of them.
	/// </summary>
	[Parameter]
	public IReadOnlyCollection<AlarmWarning>? Only { get; set; }
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes the day a missed alarm was meant to sound, in the zone it was planned in.
	/// </summary>
	/// <param name="alarm">The alarm that did not go off; its time is shown in the zone of the phone.</param>
	/// <returns>The text.</returns>
	private string When(MissedAlarm alarm)
	{
		var zone = TimeZoneInfo.TryFindSystemTimeZoneById(alarm.ZoneId, out var found) ? found : TimeZoneInfo.Utc;
		return TimeZoneInfo.ConvertTime(alarm.RingAtUtc, zone).ToString("ddd d MMM", Words.Culture);
	}
	#endregion
}
