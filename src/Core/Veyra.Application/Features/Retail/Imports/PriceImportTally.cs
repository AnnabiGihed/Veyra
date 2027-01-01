namespace Veyra.Application.Features.Retail.Imports;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Counts what a running import sees.
/// </summary>
public sealed class PriceImportTally
{
	#region Properties
	/// <summary>
	/// Gets or sets the observations read.
	/// </summary>
	public int Read { get; set; }

	/// <summary>
	/// Gets or sets the new usable observations.
	/// </summary>
	public int Accepted { get; set; }

	/// <summary>
	/// Gets or sets the observations stored before.
	/// </summary>
	public int Known { get; set; }

	/// <summary>
	/// Gets or sets the new observations held back.
	/// </summary>
	public int Quarantined { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the counts.
	/// </summary>
	/// <returns>The counts.</returns>
	public ImportCounts ToCounts() => new(Read, Accepted, Known, Quarantined);
	#endregion
}
