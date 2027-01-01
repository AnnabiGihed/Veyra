namespace Veyra.Application.Features.HealthConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What happened to the records of an import.
/// </summary>
/// <param name="Imported">Records that were stored.</param>
/// <param name="Known">Records that were already there.</param>
/// <param name="Refused">Records that were not allowed or whose feature is off.</param>
public sealed record ImportTally(
	int Imported,
	int Known,
	int Refused)
{
	#region Domain Behaviours
	/// <summary>
	/// Adds another tally.
	/// </summary>
	/// <param name="other">The other tally.</param>
	/// <returns>The sum.</returns>
	public ImportTally Plus(ImportTally other)
	{
		ArgumentNullException.ThrowIfNull(other);
		return new(Imported + other.Imported, Known + other.Known, Refused + other.Refused);
	}
	#endregion
}
