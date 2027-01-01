namespace Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what a screen has to show.
/// </summary>
public enum ScreenState
{
	/// <summary>
	/// The first read runs.
	/// </summary>
	Loading = 0,

	/// <summary>
	/// There is content.
	/// </summary>
	Ready = 1,

	/// <summary>
	/// There is nothing yet.
	/// </summary>
	Empty = 2,

	/// <summary>
	/// The feature is switched off.
	/// </summary>
	FeatureOff = 3,

	/// <summary>
	/// Nothing could be read and nothing is cached.
	/// </summary>
	Failed = 4,
}
