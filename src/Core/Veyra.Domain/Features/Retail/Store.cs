namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one shop of a chain.
/// </summary>
public sealed class Store : LightweightAggregateRoot<StoreId>
{
	#region Constants
	/// <summary>
	/// The longest key of a store at its source.
	/// </summary>
	public const int MaximumExternalKeyLength = 80;

	/// <summary>
	/// The prefix that marks the key of a store as its element on OpenStreetMap.
	/// </summary>
	public const string MapKeyPrefix = "osm:";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the chain.
	/// </summary>
	public ChainId ChainId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the name.
	/// </summary>
	public string Name { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the address.
	/// </summary>
	public string Address { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the words of the name and the address as <see cref="StoreSearchText"/> reduces them, which a search reads.
	/// </summary>
	public string SearchText { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the latitude.
	/// </summary>
	public double Latitude { get; private set; }

	/// <summary>
	/// Gets the longitude.
	/// </summary>
	public double Longitude { get; private set; }

	/// <summary>
	/// Gets the opening hours.
	/// </summary>
	public IReadOnlyList<OpeningHours> Hours { get; private set; } = [];

	/// <summary>
	/// Gets the price zone.
	/// </summary>
	public string? PriceZone { get; private set; }

	/// <summary>
	/// Gets a value indicating whether staff checked the store.
	/// </summary>
	public bool IsVerified { get; private set; }

	/// <summary>
	/// Gets the key of the store at the source that reported it.
	/// </summary>
	public string? ExternalKey { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Store"/> class for persistence.
	/// </summary>
	private Store()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Store"/> class.
	/// </summary>
	/// <param name="externalKey">The key at the source.</param>
	private Store(string? externalKey)
		: base(StoreId.New())
	{
		ExternalKey = externalKey;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Adds a store.
	/// </summary>
	/// <param name="details">The store.</param>
	/// <param name="externalKey">The key at the reporting source, or nothing for a store that staff added.</param>
	/// <returns>The store, or <c>Retail.Store.Invalid</c>.</returns>
	public static Result<Store> Create(StoreDetails details, string? externalKey)
	{
		var store = new Store(externalKey);
		var updated = store.Update(details);
		return updated.IsSuccess ? store : Result.Failure<Store>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the description.
	/// </summary>
	/// <param name="details">The store.</param>
	/// <returns>Success, or <c>Retail.Store.Invalid</c>.</returns>
	public Result Update(StoreDetails details)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(RetailErrors.StoreInvalid);
		}

		ChainId = new ChainId(details.ChainId);
		Name = details.Name;
		Address = details.Address;
		SearchText = StoreSearchText.From($"{details.Name} {details.Address}");
		Latitude = details.Latitude;
		Longitude = details.Longitude;
		Hours = details.Hours;
		PriceZone = details.PriceZone;
		IsVerified = details.IsVerified;
		Version++;
		return Result.Success();
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the external key of a store on OpenStreetMap.
	/// </summary>
	/// <param name="type">The kind of element: node, way or relation, in any case.</param>
	/// <param name="element">The number of the element.</param>
	/// <returns>The key.</returns>
	public static string MapKey(string type, string element)
	{
		ArgumentNullException.ThrowIfNull(type);
		return $"{MapKeyPrefix}{type.ToLowerInvariant()}/{element}";
	}
	#endregion
}
