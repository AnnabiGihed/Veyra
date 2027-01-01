namespace Veyra.Shared.Components;

using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Writes a length of time in hours and minutes, the same way on every screen.
/// </summary>
internal static class LengthText
{
	#region Constants
	/// <summary>
	/// The minutes of an hour.
	/// </summary>
	public const int MinutesPerHour = 60;
	#endregion

	#region Public Methods
	/// <summary>
	/// Writes a length of time in the chosen language.
	/// </summary>
	/// <param name="words">The texts of the chosen language.</param>
	/// <param name="minutes">The length in minutes, zero or more.</param>
	/// <returns>The text, such as "7 h 45 min".</returns>
	public static string Of(ILocalizer words, int minutes) =>
		words.Format("Common.HoursMinutes", minutes / MinutesPerHour, minutes % MinutesPerHour);
	#endregion
}
