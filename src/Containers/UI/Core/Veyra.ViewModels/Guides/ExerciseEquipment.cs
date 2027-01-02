namespace Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What an exercise needs, to find those that are possible with what is free.
/// </summary>
public enum ExerciseEquipment
{
	/// <summary>
	/// A bar with plates.
	/// </summary>
	Barbell = 0,

	/// <summary>
	/// One or two dumbbells.
	/// </summary>
	Dumbbells = 1,

	/// <summary>
	/// A cable station.
	/// </summary>
	Cable = 2,

	/// <summary>
	/// A machine with a fixed movement.
	/// </summary>
	Machine = 3,

	/// <summary>
	/// Nothing but the floor or a wall.
	/// </summary>
	Bodyweight = 4,

	/// <summary>
	/// A bar to hang from.
	/// </summary>
	PullUpBar = 5,

	/// <summary>
	/// An elastic band.
	/// </summary>
	Band = 6,

	/// <summary>
	/// A kettlebell.
	/// </summary>
	Kettlebell = 7,

	/// <summary>
	/// A treadmill, bike, rower or similar.
	/// </summary>
	CardioMachine = 8,

	/// <summary>
	/// Something else, such as a bench, a box or a ball.
	/// </summary>
	Other = 9,
}
