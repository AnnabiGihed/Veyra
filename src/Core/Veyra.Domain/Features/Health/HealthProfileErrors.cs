namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of the health profile.
/// </summary>
public static class HealthProfileErrors
{
	#region Static Instances
	/// <summary>
	/// No health profile was saved.
	/// </summary>
	public static readonly Error NotFound = new("Health.Profile.NotFound", "No health profile was saved.");

	/// <summary>
	/// Save the health profile first.
	/// </summary>
	public static readonly Error Missing = new("Health.Profile.Missing", "Save the health profile first.");

	/// <summary>
	/// The profile changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Health.Profile.VersionMismatch", "The profile changed since it was read.");

	/// <summary>
	/// The height must be between 120 and 230 centimetres.
	/// </summary>
	public static readonly Error HeightInvalid = new("Health.Profile.HeightInvalid", "The height must be between 120 and 230 centimetres.");

	/// <summary>
	/// The waist must be between 40 and 200 centimetres.
	/// </summary>
	public static readonly Error WaistInvalid = new("Health.Profile.WaistInvalid", "The waist must be between 40 and 200 centimetres.");

	/// <summary>
	/// The birth date is not plausible.
	/// </summary>
	public static readonly Error BirthDateInvalid = new("Health.Profile.BirthDateInvalid", "The birth date is not plausible.");
	#endregion
}
