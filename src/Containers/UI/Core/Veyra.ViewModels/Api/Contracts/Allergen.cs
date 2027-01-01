namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the fourteen allergens of Annex II of Regulation (EU) No 1169/2011.
/// </summary>
public enum Allergen
{
	/// <summary>
	/// Cereals that contain gluten.
	/// </summary>
	Gluten = 0,

	/// <summary>
	/// Shellfish such as shrimp and crab.
	/// </summary>
	Crustaceans = 1,

	/// <summary>
	/// Eggs and products made of them.
	/// </summary>
	Eggs = 2,

	/// <summary>
	/// Fish and products made of it.
	/// </summary>
	Fish = 3,

	/// <summary>
	/// Peanuts, which are not tree nuts.
	/// </summary>
	Peanuts = 4,

	/// <summary>
	/// Soya beans and products made of them.
	/// </summary>
	Soybeans = 5,

	/// <summary>
	/// Milk, including lactose.
	/// </summary>
	Milk = 6,

	/// <summary>
	/// Tree nuts such as almonds and hazelnuts.
	/// </summary>
	Nuts = 7,

	/// <summary>
	/// Celery, including celeriac.
	/// </summary>
	Celery = 8,

	/// <summary>
	/// Mustard and its seeds.
	/// </summary>
	Mustard = 9,

	/// <summary>
	/// Sesame seeds and oil.
	/// </summary>
	Sesame = 10,

	/// <summary>
	/// Sulphur dioxide and sulphites, used as preservatives.
	/// </summary>
	Sulphites = 11,

	/// <summary>
	/// Lupin beans and flour.
	/// </summary>
	Lupin = 12,

	/// <summary>
	/// Molluscs such as mussels and squid.
	/// </summary>
	Molluscs = 13,
}
