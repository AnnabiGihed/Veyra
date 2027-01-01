namespace Veyra.Shared.Components;

using System.Globalization;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Writes a set of an exercise in one short line, such as "10 × 40 kg" or "5 km, 28:30".
/// </summary>
internal static class SetText
{
	#region Constants
	/// <summary>
	/// The metres in a kilometre, from which a distance is written in kilometres.
	/// </summary>
	public const int MetersPerKilometer = 1000;

	/// <summary>
	/// The seconds in a minute.
	/// </summary>
	public const int SecondsPerMinute = 60;
	#endregion

	#region Public Methods
	/// <summary>
	/// Writes the filled-in values of a set.
	/// </summary>
	/// <param name="words">The texts of the chosen language.</param>
	/// <param name="set">The set.</param>
	/// <returns>The line.</returns>
	public static string Of(ILocalizer words, ExerciseSet set)
	{
		var weight = set.WeightKg is { } kilograms and > 0 ? words.Format("Gym.Kg", kilograms.ToString("0.##", words.Culture)) : null;
		var reps = set.Reps is { } count ? words.Format("Gym.RepsCount", count) : null;
		var effort = (reps, weight) switch
		{
			({ } counted, { } lifted) => $"{counted} × {lifted}",
			_ => reps ?? weight,
		};
		return string.Join(", ", new[] { Distance(words, set.DistanceMeters), Duration(set.Seconds), effort }.Where(part => part is not null));
	}

	/// <summary>
	/// Writes a time as minutes and seconds.
	/// </summary>
	/// <param name="seconds">The seconds, or <see langword="null"/>.</param>
	/// <returns>The time, or <see langword="null"/>.</returns>
	public static string? Duration(int? seconds) =>
		seconds is { } time ? string.Create(CultureInfo.InvariantCulture, $"{time / SecondsPerMinute}:{time % SecondsPerMinute:00}") : null;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes a distance in metres, or in kilometres from one kilometre on.
	/// </summary>
	/// <param name="words">The texts of the chosen language.</param>
	/// <param name="meters">The metres, or <see langword="null"/>.</param>
	/// <returns>The distance, or <see langword="null"/>.</returns>
	private static string? Distance(ILocalizer words, int? meters) => meters switch
	{
		null => null,
		< MetersPerKilometer => words.Format("Gym.Meters", meters),
		_ => words.Format("Gym.Kilometers", (meters.Value / (decimal)MetersPerKilometer).ToString("0.###", words.Culture)),
	};
	#endregion
}
