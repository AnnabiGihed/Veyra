namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how a person travels to work. Values are stored, so new ones are only appended.
/// </summary>
public enum CommuteMode
{
	/// <summary>
	/// No travel; work is at home.
	/// </summary>
	None = 0,

	/// <summary>
	/// On foot.
	/// </summary>
	Walk = 1,

	/// <summary>
	/// By bicycle.
	/// </summary>
	Bike = 2,

	/// <summary>
	/// By car.
	/// </summary>
	Car = 3,

	/// <summary>
	/// By train, tram, metro or bus.
	/// </summary>
	PublicTransport = 4,
}
