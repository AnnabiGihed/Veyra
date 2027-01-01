namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : How active a person says an ordinary week is.
/// </summary>
public enum ActivityLevel
{
	/// <summary>
	/// Mostly seated, little planned movement.
	/// </summary>
	Sedentary = 0,

	/// <summary>
	/// Light activity on one to three days.
	/// </summary>
	Light = 1,

	/// <summary>
	/// Moderate activity on three to five days.
	/// </summary>
	Moderate = 2,

	/// <summary>
	/// Hard activity on most days.
	/// </summary>
	High = 3,
}
