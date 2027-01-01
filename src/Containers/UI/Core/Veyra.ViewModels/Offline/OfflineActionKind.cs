namespace Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the four writes that may be made without a connection.
/// </summary>
public enum OfflineActionKind
{
	/// <summary>
	/// Something eaten.
	/// </summary>
	AddFood = 0,

	/// <summary>
	/// A drink.
	/// </summary>
	AddWater = 1,

	/// <summary>
	/// A routine task checked off.
	/// </summary>
	RoutineCheckOff = 2,

	/// <summary>
	/// A shopping item checked off.
	/// </summary>
	ShoppingCheckOff = 3,

	/// <summary>
	/// A night that was slept.
	/// </summary>
	LogSleep = 4,

	/// <summary>
	/// A gym workout that was done.
	/// </summary>
	LogSession = 5,
}
