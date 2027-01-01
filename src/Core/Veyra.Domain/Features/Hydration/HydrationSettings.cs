namespace Veyra.Domain.Features.Hydration;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the water tracking choices of one account.
/// </summary>
public sealed class HydrationSettings : LightweightAggregateRoot<AccountId>
{
	#region Constants
	/// <summary>
	/// The most quick-add amounts an account may configure.
	/// </summary>
	public const int MaximumQuickAmounts = 6;

	/// <summary>
	/// The most reminders a day.
	/// </summary>
	public const int MaximumReminders = 12;
	#endregion

	#region Fields
	/// <summary>
	/// The amounts behind <see cref="QuickAmountsMl"/>.
	/// </summary>
	private readonly List<int> quickAmountsMl = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the own target.
	/// </summary>
	public int? OverrideTargetMl { get; private set; }

	/// <summary>
	/// Gets the start of the waking hours.
	/// </summary>
	public TimeOnly WakingFrom { get; private set; }

	/// <summary>
	/// Gets the end of the waking hours.
	/// </summary>
	public TimeOnly WakingTo { get; private set; }

	/// <summary>
	/// Gets a value indicating whether reminders are on.
	/// </summary>
	public bool RemindersEnabled { get; private set; }

	/// <summary>
	/// Gets the most reminders a day.
	/// </summary>
	public int MaxRemindersPerDay { get; private set; }

	/// <summary>
	/// Gets the start of the quiet hours.
	/// </summary>
	public TimeOnly? QuietFrom { get; private set; }

	/// <summary>
	/// Gets the end of the quiet hours.
	/// </summary>
	public TimeOnly? QuietTo { get; private set; }

	/// <summary>
	/// Gets the quick amounts.
	/// </summary>
	public IReadOnlyCollection<int> QuickAmountsMl => quickAmountsMl.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="HydrationSettings"/> class for the persistence layer.
	/// </summary>
	private HydrationSettings()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="HydrationSettings"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private HydrationSettings(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates empty settings that still have to be updated.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The settings.</returns>
	public static HydrationSettings Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the choices.
	/// </summary>
	/// <param name="details">The choices.</param>
	/// <param name="lowestTargetMl">The lowest own target the policy allows.</param>
	/// <param name="highestTargetMl">The highest own target the policy allows.</param>
	/// <returns>Success, or a validation failure.</returns>
	public Result Update(HydrationDetails details, int lowestTargetMl, int highestTargetMl)
	{
		ArgumentNullException.ThrowIfNull(details);
		if (details.OverrideTargetMl < lowestTargetMl || details.OverrideTargetMl > highestTargetMl || !IsAllowed(details))
		{
			return Result.Failure(HydrationErrors.SettingsInvalid);
		}

		OverrideTargetMl = details.OverrideTargetMl;
		WakingFrom = details.WakingFrom;
		WakingTo = details.WakingTo;
		RemindersEnabled = details.RemindersEnabled;
		MaxRemindersPerDay = details.MaxRemindersPerDay;
		QuietFrom = details.QuietFrom;
		QuietTo = details.QuietTo;
		quickAmountsMl.Clear();
		quickAmountsMl.AddRange(details.QuickAmountsMl);
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Gives the choices as one value.
	/// </summary>
	/// <returns>The details.</returns>
	public HydrationDetails ToDetails() =>
		new(OverrideTargetMl, quickAmountsMl.ToList(), WakingFrom, WakingTo, RemindersEnabled, MaxRemindersPerDay, QuietFrom, QuietTo);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the values that do not depend on the policy.
	/// </summary>
	/// <param name="details">The choices.</param>
	/// <returns>True when allowed.</returns>
	private static bool IsAllowed(HydrationDetails details) =>
		details.QuickAmountsMl.Count is > 0 and <= MaximumQuickAmounts
		&& details.QuickAmountsMl.All(amount => amount is >= WaterEntry.MinimumMl and <= WaterEntry.MaximumMl)
		&& details.MaxRemindersPerDay is >= 0 and <= MaximumReminders
		&& details.WakingFrom != details.WakingTo
		&& details.QuietFrom.HasValue == details.QuietTo.HasValue;
	#endregion
}
