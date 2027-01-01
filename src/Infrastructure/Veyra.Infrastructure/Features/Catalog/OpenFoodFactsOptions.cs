namespace Veyra.Infrastructure.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures the barcode lookup. It is switched off unless an installation turns it on.
/// </summary>
public sealed class OpenFoodFactsOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "FoodLookup:OpenFoodFacts";
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the address of the database.
	/// </summary>
	public Uri BaseAddress { get; set; } = new("https://world.openfoodfacts.org");

	/// <summary>
	/// Gets or sets a value indicating whether lookups are made.
	/// </summary>
	public bool IsEnabled { get; set; }

	/// <summary>
	/// Gets or sets how the application names itself to the database.
	/// </summary>
	public string UserAgent { get; set; } = "Veyra/1.0";
	#endregion
}
