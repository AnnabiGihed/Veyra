namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The part of the body an exercise trains, to find it in the list.
/// </summary>
public enum BodyArea
{
	/// <summary>
	/// The chest.
	/// </summary>
	Chest = 0,

	/// <summary>
	/// The back and the neck.
	/// </summary>
	Back = 1,

	/// <summary>
	/// The shoulders.
	/// </summary>
	Shoulders = 2,

	/// <summary>
	/// The upper and lower arms.
	/// </summary>
	Arms = 3,

	/// <summary>
	/// The belly and the trunk.
	/// </summary>
	Core = 4,

	/// <summary>
	/// The legs and the buttocks.
	/// </summary>
	Legs = 5,

	/// <summary>
	/// Several large muscle groups at once.
	/// </summary>
	FullBody = 6,

	/// <summary>
	/// The heart and the lungs.
	/// </summary>
	Cardio = 7,

	/// <summary>
	/// Stretching, balance and mobility.
	/// </summary>
	Mobility = 8,
}
