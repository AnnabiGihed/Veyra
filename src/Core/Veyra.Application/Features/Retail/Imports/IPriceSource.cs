namespace Veyra.Application.Features.Retail.Imports;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads prices a source publishes.
/// </summary>
public interface IPriceSource
{
	#region Properties
	/// <summary>
	/// Gets the name the grant and the observations carry.
	/// </summary>
	string Name { get; }

	/// <summary>
	/// Gets a value indicating whether the source is switched on in this installation.
	/// </summary>
	bool IsEnabled { get; }

	/// <summary>
	/// Gets how often the source publishes.
	/// </summary>
	SourceCadence Cadence { get; }

	/// <summary>
	/// Gets the parts the source is read in.
	/// </summary>
	IReadOnlyList<string> Partitions { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Reads the prices of one part as a stream.
	/// </summary>
	/// <param name="partition">The part.</param>
	/// <param name="chainNames">The chains whose stores are wanted.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The prices.</returns>
	IAsyncEnumerable<SourcePrice> ReadAsync(string partition, IReadOnlyList<string> chainNames, CancellationToken cancellationToken);
	#endregion
}
