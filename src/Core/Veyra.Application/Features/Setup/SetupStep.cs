namespace Veyra.Application.Features.Setup;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Names a part of the guided setup, in the order the app asks for it. The names are part of the API contract.
/// </summary>
public enum SetupStep
{
	/// <summary>
	/// No feature is on yet.
	/// </summary>
	Features = 0,

	/// <summary>
	/// The work week, the trip to work and the sleep need, which decide the alarms.
	/// </summary>
	Sleep = 1,

	/// <summary>
	/// The body data, the weight and the confirmed target, which decide calories and portions.
	/// </summary>
	Body = 2,

	/// <summary>
	/// Allergies, diets and cooking time, which decide the suggested meals.
	/// </summary>
	Meals = 3,

	/// <summary>
	/// The shopping day and the stores, which decide the shopping list and its prices.
	/// </summary>
	Shopping = 4,
}
