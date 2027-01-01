namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says when a routine task may be done. Values are stored, so new ones are only appended.
/// </summary>
public enum RoutinePlacement
{
	/// <summary>
	/// Done in the morning.
	/// </summary>
	Morning = 0,

	/// <summary>
	/// Done in the evening.
	/// </summary>
	Evening = 1,

	/// <summary>
	/// May be done morning or evening.
	/// </summary>
	Either = 2,
}
