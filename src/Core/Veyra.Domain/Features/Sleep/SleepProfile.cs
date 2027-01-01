namespace Veyra.Domain.Features.Sleep;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the one sleep and work profile of an account from which every plan is calculated.
/// </summary>
public sealed class SleepProfile : LightweightAggregateRoot<AccountId>
{
	#region Fields
	/// <summary>
	/// The rows behind <see cref="Days"/>.
	/// </summary>
	private readonly List<WorkDay> days = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the usual work of each weekday.
	/// </summary>
	public IReadOnlyCollection<WorkDay> Days => days.AsReadOnly();

	/// <summary>
	/// Gets how the person travels.
	/// </summary>
	public CommuteMode CommuteMode { get; private set; }

	/// <summary>
	/// Gets the usual one-way commute in minutes.
	/// </summary>
	public int CommuteMinutes { get; private set; }

	/// <summary>
	/// Gets the margin before work starts in minutes.
	/// </summary>
	public int ArrivalBufferMinutes { get; private set; }

	/// <summary>
	/// Gets the margin for a slow commute in minutes.
	/// </summary>
	public int VariabilityBufferMinutes { get; private set; }

	/// <summary>
	/// Gets the sleep the person wants in minutes.
	/// </summary>
	public int SleepNeedMinutes { get; private set; }

	/// <summary>
	/// Gets the time to fall asleep in minutes.
	/// </summary>
	public int SleepOnsetMinutes { get; private set; }

	/// <summary>
	/// Gets the quiet time before lights-out in minutes.
	/// </summary>
	public int WindDownMinutes { get; private set; }

	/// <summary>
	/// Gets the time to leave the bed in minutes.
	/// </summary>
	public int GetUpMinutes { get; private set; }

	/// <summary>
	/// Gets the spare time in the morning in minutes.
	/// </summary>
	public int MorningBufferMinutes { get; private set; }

	/// <summary>
	/// Gets the wake time on days without work, or <see langword="null"/> for no alarm.
	/// </summary>
	public TimeOnly? FreeDayWake { get; private set; }

	/// <summary>
	/// Gets the earliest acceptable wake time.
	/// </summary>
	public TimeOnly? EarliestWake { get; private set; }

	/// <summary>
	/// Gets the latest acceptable lights-out.
	/// </summary>
	public TimeOnly? LatestBedtime { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SleepProfile"/> class for the persistence layer.
	/// </summary>
	private SleepProfile()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SleepProfile"/> class.
	/// </summary>
	/// <param name="accountId">The account the profile belongs to.</param>
	private SleepProfile(AccountId accountId)
		: base(accountId)
	{
		foreach (var day in Enum.GetValues<DayOfWeek>())
		{
			days.Add(new WorkDay(day));
		}
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates an empty profile that <see cref="Update"/> fills before its first save.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>A profile at version zero.</returns>
	public static SleepProfile Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the settings.
	/// </summary>
	/// <param name="settings">The new settings.</param>
	/// <returns>Success, or the validation failure of <see cref="SleepSettings.Validate"/>.</returns>
	public Result Update(SleepSettings settings)
	{
		ArgumentNullException.ThrowIfNull(settings);
		var valid = settings.Validate();
		if (valid.IsFailure)
		{
			return valid;
		}

		foreach (var day in days)
		{
			day.Apply(settings.HoursOf(day.Day));
		}

		CommuteMode = settings.CommuteMode;
		CommuteMinutes = settings.CommuteMinutes;
		ArrivalBufferMinutes = settings.ArrivalBufferMinutes;
		VariabilityBufferMinutes = settings.VariabilityBufferMinutes;
		SleepNeedMinutes = settings.SleepNeedMinutes;
		SleepOnsetMinutes = settings.SleepOnsetMinutes;
		WindDownMinutes = settings.WindDownMinutes;
		GetUpMinutes = settings.GetUpMinutes;
		MorningBufferMinutes = settings.MorningBufferMinutes;
		FreeDayWake = settings.FreeDayWake;
		EarliestWake = settings.EarliestWake;
		LatestBedtime = settings.LatestBedtime;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Gives the settings as a value, with the days from Monday to Sunday.
	/// </summary>
	/// <returns>The settings.</returns>
	public SleepSettings ToSettings() => new(
		[.. days.OrderBy(day => ((int)day.Day + SleepSettings.DaysPerWeek - 1) % SleepSettings.DaysPerWeek).Select(day => day.ToHours())],
		CommuteMode,
		CommuteMinutes,
		ArrivalBufferMinutes,
		VariabilityBufferMinutes,
		SleepNeedMinutes,
		SleepOnsetMinutes,
		WindDownMinutes,
		GetUpMinutes,
		MorningBufferMinutes,
		FreeDayWake,
		EarliestWake,
		LatestBedtime);
	#endregion
}
