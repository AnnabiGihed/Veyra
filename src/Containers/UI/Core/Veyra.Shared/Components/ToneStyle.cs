namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Maps a <see cref="Tone"/> to the class of the stylesheet that sets its colours.
/// </summary>
internal static class ToneStyle
{
	#region Public Methods
	/// <summary>
	/// Gets the class of a tone.
	/// </summary>
	/// <param name="tone">The tone.</param>
	/// <returns>The class name, or an empty text for the colour of the app.</returns>
	public static string ClassOf(Tone tone) => tone switch
	{
		Tone.Sleep => "vy-tone-sleep",
		Tone.Meals => "vy-tone-meals",
		Tone.Water => "vy-tone-water",
		Tone.Shopping => "vy-tone-shopping",
		Tone.Activity => "vy-tone-activity",
		Tone.Health => "vy-tone-health",
		_ => string.Empty,
	};
	#endregion
}
