namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a store while staff create or change it.
/// </summary>
public sealed class StoreForm
{
	#region Properties
	/// <summary>
	/// Gets the identifier of the changed store, or nothing for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version the change builds on, or nothing for a new store.
	/// </summary>
	public int? Version { get; private init; }

	/// <summary>
	/// Gets or sets the chain.
	/// </summary>
	public Guid? ChainId { get; set; } = ShopChains.Colruyt;

	/// <summary>
	/// Gets or sets the name.
	/// </summary>
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the address.
	/// </summary>
	public string Address { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the latitude.
	/// </summary>
	public double? Latitude { get; set; }

	/// <summary>
	/// Gets or sets the longitude.
	/// </summary>
	public double? Longitude { get; set; }

	/// <summary>
	/// Gets the opening hours.
	/// </summary>
	public IList<OpeningHoursForm> Hours { get; private init; } = [];

	/// <summary>
	/// Gets or sets the price zone.
	/// </summary>
	public string PriceZone { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets a value indicating whether staff checked the data.
	/// </summary>
	public bool IsVerified { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored store.
	/// </summary>
	/// <param name="store">The stored store.</param>
	/// <returns>The form of a change.</returns>
	public static StoreForm From(StoreView store)
	{
		ArgumentNullException.ThrowIfNull(store);
		var details = store.Details;
		return new StoreForm
		{
			Id = store.Id,
			Version = store.Version,
			ChainId = details.ChainId,
			Name = details.Name,
			Address = details.Address,
			Latitude = details.Latitude,
			Longitude = details.Longitude,
			Hours = [.. details.Hours.Select(OpeningHoursForm.From)],
			PriceZone = details.PriceZone ?? string.Empty,
			IsVerified = details.IsVerified,
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that saves the store.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveStoreRequest ToRequest() => new(
		ChainId.GetValueOrDefault(),
		Name.Trim(),
		Address.Trim(),
		Latitude.GetValueOrDefault(),
		Longitude.GetValueOrDefault(),
		[.. Hours.Select(hours => hours.ToHours())],
		FormText.Optional(PriceZone),
		IsVerified,
		Version);
	#endregion
}
