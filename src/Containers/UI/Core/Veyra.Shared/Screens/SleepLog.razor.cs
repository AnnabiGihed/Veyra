namespace Veyra.Shared.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records nights by hand and compares two weeks.
/// </summary>
public partial class SleepLog
{
	#region Private Helpers
	/// <summary>
	/// Writes a length of time, or a dash when nothing was recorded.
	/// </summary>
	/// <param name="minutes">The length in minutes, or <see langword="null"/> when it is unknown.</param>
	/// <returns>The text to show.</returns>
	private string Minutes(int? minutes) => minutes is { } value ? F("Common.Minutes", value) : "-";
	#endregion
}
