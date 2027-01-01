namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Grades a price by the age of its observation or confirmation, never by the time it was imported.
/// </summary>
public static class PriceFreshness
{
	#region Static Instances
	/// <summary>
	/// The age below which a price counts as fresh.
	/// </summary>
	private static readonly TimeSpan FreshLimit = TimeSpan.FromHours(24);

	/// <summary>
	/// The age below which a price that is no longer fresh still counts as recent.
	/// </summary>
	private static readonly TimeSpan RecentLimit = TimeSpan.FromHours(72);

	/// <summary>
	/// The age from which a price counts as unavailable instead of stale.
	/// </summary>
	private static readonly TimeSpan StaleLimit = TimeSpan.FromDays(7);
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the moment a price was last known to hold.
	/// </summary>
	/// <param name="observedAtUtc">When it was seen.</param>
	/// <param name="confirmedAtUtc">When it was confirmed.</param>
	/// <returns>The later of the two.</returns>
	public static DateTimeOffset KnownAt(DateTimeOffset observedAtUtc, DateTimeOffset? confirmedAtUtc) =>
		confirmedAtUtc > observedAtUtc ? confirmedAtUtc.Value : observedAtUtc;

	/// <summary>
	/// Grades a price.
	/// </summary>
	/// <param name="observedAtUtc">When it was seen.</param>
	/// <param name="confirmedAtUtc">When it was confirmed.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The grade.</returns>
	public static FreshnessLevel Of(DateTimeOffset observedAtUtc, DateTimeOffset? confirmedAtUtc, DateTimeOffset now)
	{
		var age = now - KnownAt(observedAtUtc, confirmedAtUtc);
		if (age < FreshLimit)
		{
			return FreshnessLevel.Fresh;
		}

		if (age < RecentLimit)
		{
			return FreshnessLevel.Recent;
		}

		return age < StaleLimit ? FreshnessLevel.Stale : FreshnessLevel.Unavailable;
	}
	#endregion
}
