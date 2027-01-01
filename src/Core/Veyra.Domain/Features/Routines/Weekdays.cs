namespace Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a set of weekdays. The bits are stored.
/// </summary>
[Flags]
public enum Weekdays
{
	/// <summary>
	/// No day.
	/// </summary>
	None = 0,

	/// <summary>
	/// Monday.
	/// </summary>
	Monday = 1,

	/// <summary>
	/// Tuesday.
	/// </summary>
	Tuesday = 2,

	/// <summary>
	/// Wednesday.
	/// </summary>
	Wednesday = 4,

	/// <summary>
	/// Thursday.
	/// </summary>
	Thursday = 8,

	/// <summary>
	/// Friday.
	/// </summary>
	Friday = 16,

	/// <summary>
	/// Saturday.
	/// </summary>
	Saturday = 32,

	/// <summary>
	/// Sunday.
	/// </summary>
	Sunday = 64,
}
