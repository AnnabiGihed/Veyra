namespace Veyra.Application.Features.Catalog.Seed;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Provides the starter content Veyra ships with.
/// </summary>
public interface ICatalogSampleSource
{
	#region Methods
	/// <summary>
	/// Reads the starter content.
	/// </summary>
	/// <returns>The starter content.</returns>
	SampleCatalog Read();

	/// <summary>
	/// Reads the shops, apart from the other content because there are thousands.
	/// </summary>
	/// <returns>The shops.</returns>
	IReadOnlyList<SampleStore> ReadStores();
	#endregion
}
