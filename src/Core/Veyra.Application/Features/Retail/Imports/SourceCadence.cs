namespace Veyra.Application.Features.Retail.Imports;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how often a source publishes.
/// </summary>
public enum SourceCadence
{
	/// <summary>
	/// Once a day.
	/// </summary>
	Daily = 0,

	/// <summary>
	/// Feeds that can be checked every six hours.
	/// </summary>
	SixHourly = 1,
}
