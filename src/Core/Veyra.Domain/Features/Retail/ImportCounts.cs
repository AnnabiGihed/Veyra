namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Counts what an import run saw.
/// </summary>
/// <param name="Read">The observations read.</param>
/// <param name="Accepted">The new usable observations.</param>
/// <param name="Known">The observations stored before.</param>
/// <param name="Quarantined">The new observations held back.</param>
public sealed record ImportCounts(int Read, int Accepted, int Known, int Quarantined)
{
	#region Static Instances
	/// <summary>
	/// Gets the counts before anything was read.
	/// </summary>
	public static ImportCounts None { get; } = new(0, 0, 0, 0);
	#endregion
}
