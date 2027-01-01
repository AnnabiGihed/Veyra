namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries meal preferences.
/// </summary>
public sealed record SaveMealPreferencesRequest
{
	#region Properties
	/// <summary>
	/// Gets the preferences.
	/// </summary>
	[Required]
	public required MealPreferenceDetails Details { get; init; }

	/// <summary>
	/// Gets the version that was read; zero for the first save.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
