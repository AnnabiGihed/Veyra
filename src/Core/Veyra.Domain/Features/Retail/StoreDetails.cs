namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a store.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="Name">The name.</param>
/// <param name="Address">The address.</param>
/// <param name="Latitude">The latitude in degrees.</param>
/// <param name="Longitude">The longitude in degrees.</param>
/// <param name="Hours">The opening hours; a weekday without an entry is unknown or closed.</param>
/// <param name="PriceZone">The price zone, when the chain prices by zone.</param>
/// <param name="IsVerified">Whether staff checked the store.</param>
public sealed record StoreDetails(
	Guid ChainId,
	string Name,
	string Address,
	double Latitude,
	double Longitude,
	IReadOnlyList<OpeningHours> Hours,
	string? PriceZone,
	bool IsVerified)
{
	#region Constants
	/// <summary>
	/// The most characters of a store name or brand.
	/// </summary>
	public const int MaximumNameLength = 120;

	/// <summary>
	/// The most characters of a store address.
	/// </summary>
	public const int MaximumAddressLength = 200;

	/// <summary>
	/// The most characters of a price zone.
	/// </summary>
	public const int MaximumZoneLength = 40;

	/// <summary>
	/// The largest latitude in degrees, north or south.
	/// </summary>
	public const double MaximumLatitude = 90;

	/// <summary>
	/// The largest longitude in degrees, east or west.
	/// </summary>
	public const double MaximumLongitude = 180;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether every value is within its limits.
	/// </summary>
	public bool IsValid => HasValidTexts && HasValidPosition && HasValidHours;

	/// <summary>
	/// Gets a value indicating whether the texts fit.
	/// </summary>
	private bool HasValidTexts =>
		!string.IsNullOrWhiteSpace(Name) && Name.Length <= MaximumNameLength
		&& Address is { Length: <= MaximumAddressLength }
		&& !(PriceZone?.Length > MaximumZoneLength);

	/// <summary>
	/// Gets a value indicating whether the position is on earth.
	/// </summary>
	private bool HasValidPosition => Math.Abs(Latitude) <= MaximumLatitude && Math.Abs(Longitude) <= MaximumLongitude;

	/// <summary>
	/// Gets a value indicating whether each weekday has at most one interval.
	/// </summary>
	private bool HasValidHours =>
		Hours is not null
		&& Hours.All(hours => Enum.IsDefined(hours.Day) && hours.Opens < hours.Closes)
		&& Hours.Select(hours => hours.Day).Distinct().Count() == Hours.Count;
	#endregion
}
