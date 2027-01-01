namespace Veyra.ApiService.Features.Hydration;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the water settings.
/// </summary>
public sealed record SaveHydrationSettingsRequest
{
	#region Properties
	/// <summary>
	/// Gets the own target.
	/// </summary>
	public int? OverrideTargetMl { get; init; }

	/// <summary>
	/// Gets the quick amounts.
	/// </summary>
	[Required]
	public required IReadOnlyList<int> QuickAmountsMl { get; init; }

	/// <summary>
	/// Gets the start of the waking hours.
	/// </summary>
	[Required]
	public required TimeOnly WakingFrom { get; init; }

	/// <summary>
	/// Gets the end of the waking hours.
	/// </summary>
	[Required]
	public required TimeOnly WakingTo { get; init; }

	/// <summary>
	/// Gets a value indicating whether reminders are on.
	/// </summary>
	[Required]
	public required bool RemindersEnabled { get; init; }

	/// <summary>
	/// Gets the most reminders a day.
	/// </summary>
	[Required]
	public required int MaxRemindersPerDay { get; init; }

	/// <summary>
	/// Gets the start of the quiet hours.
	/// </summary>
	public TimeOnly? QuietFrom { get; init; }

	/// <summary>
	/// Gets the end of the quiet hours.
	/// </summary>
	public TimeOnly? QuietTo { get; init; }

	/// <summary>
	/// Gets the version that was read; zero for the first save.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the domain details.
	/// </summary>
	/// <returns>The details.</returns>
	public HydrationDetails ToDetails() => new(
		OverrideTargetMl,
		QuickAmountsMl,
		WakingFrom,
		WakingTo,
		RemindersEnabled,
		MaxRemindersPerDay,
		QuietFrom,
		QuietTo);
	#endregion
}
