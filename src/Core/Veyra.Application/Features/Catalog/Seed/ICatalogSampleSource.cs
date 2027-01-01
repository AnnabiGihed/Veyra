namespace Veyra.Application.Features.Catalog.Seed;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Provides the development sample catalogue.
/// </summary>
public interface ICatalogSampleSource
{
	#region Methods
	/// <summary>
	/// Reads the sample catalogue.
	/// </summary>
	/// <returns>The catalogue.</returns>
	SampleCatalog Read();
	#endregion
}
