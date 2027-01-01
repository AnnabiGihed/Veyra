namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sets leave, sickness, early starts and disruptions on single days and lists the public holidays.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class DayOverridesViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Constants
	/// <summary>
	/// The days ahead whose overrides are listed.
	/// </summary>
	private const int AheadDays = 60;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the overridden days.
	/// </summary>
	public IReadOnlyList<DayOverrideView> Overrides { get; private set; } = [];

	/// <summary>
	/// Gets the public holidays still to come this year.
	/// </summary>
	public IReadOnlyList<PublicHoliday> Holidays { get; private set; } = [];

	/// <summary>
	/// Gets or sets the day to override.
	/// </summary>
	public DateOnly Date { get; set; }

	/// <summary>
	/// Gets or sets what is different that day.
	/// </summary>
	public DayOverrideKind Kind { get; set; } = DayOverrideKind.Leave;

	/// <summary>
	/// Gets or sets the changed start time of work.
	/// </summary>
	public TimeOnly? StartTime { get; set; }

	/// <summary>
	/// Gets or sets the extra minutes of travel.
	/// </summary>
	public int? ExtraCommuteMinutes { get; set; }

	/// <summary>
	/// Gets a value indicating whether the chosen kind takes a start time.
	/// </summary>
	public bool NeedsStartTime => Kind is DayOverrideKind.EarlyStart or DayOverrideKind.LateStart or DayOverrideKind.WorkOnHoliday;

	/// <summary>
	/// Gets a value indicating whether the chosen kind takes extra travel time.
	/// </summary>
	public bool NeedsExtraCommute => Kind == DayOverrideKind.Disruption;
	#endregion

	#region Public Methods
	/// <summary>
	/// Saves the override in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task SaveAsync(CancellationToken cancellationToken)
	{
		var body = new DayOverrideRequest(Kind, NeedsStartTime ? StartTime : null, NeedsExtraCommute ? ExtraCommuteMinutes : null);
		if (await ApplyAsync(Endpoints.SaveOverride(Date, body), cancellationToken).ConfigureAwait(false))
		{
			// The confirmed plan stays until a new proposal is confirmed.
			Say("Overrides.ProposeAgain", isProblem: false);
		}
	}

	/// <summary>
	/// Removes the override of a day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task RemoveAsync(DateOnly date, CancellationToken cancellationToken) =>
		ApplyAsync(Endpoints.DeleteOverride(date), cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Overrides.Count > 0 || Holidays.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		if (Date == default)
		{
			Date = today.AddDays(1);
		}

		Overrides = await ReadAsync(Endpoints.DayOverrides(today, today.AddDays(AheadDays)), cancellationToken).ConfigureAwait(false) ?? [];
		if (State is not (ScreenState.FeatureOff or ScreenState.Failed))
		{
			var holidays = await ReadAsync(Endpoints.Holidays(today.Year), cancellationToken).ConfigureAwait(false) ?? [];
			Holidays = holidays.Where(holiday => holiday.Date >= today).ToList();
		}
	}
	#endregion
}
