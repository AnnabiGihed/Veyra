namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a shop chain. The supported chains are seeded with the database.
/// </summary>
public sealed class Chain : Entity<ChainId>
{
	#region Constants
	/// <summary>
	/// The most characters of a shop chain's name.
	/// </summary>
	public const int MaximumNameLength = 80;
	#endregion

	#region Static Instances
	/// <summary>
	/// The identifier of the seeded Colruyt chain.
	/// </summary>
	public static readonly ChainId ColruytId = new(new Guid("0193b000-0000-7000-8000-000000000001"));

	/// <summary>
	/// The identifier of the seeded Carrefour chain.
	/// </summary>
	public static readonly ChainId CarrefourId = new(new Guid("0193b000-0000-7000-8000-000000000002"));

	/// <summary>
	/// The supermarket chains of Belgium that are seeded with the database. An identifier is never reused or changed.
	/// </summary>
	public static readonly IReadOnlyList<Chain> Supported =
	[
		new(ColruytId, "Colruyt"),
		new(CarrefourId, "Carrefour"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000003")), "Delhaize"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000004")), "Aldi"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000005")), "Lidl"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000006")), "Albert Heijn"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000007")), "Okay"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000008")), "Spar"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-000000000009")), "Intermarché"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-00000000000a")), "Jumbo"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-00000000000b")), "Bio-Planet"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-00000000000c")), "Alvo"),
		new(new ChainId(new Guid("0193b000-0000-7000-8000-00000000000d")), "Louis Delhaize"),
	];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the name.
	/// </summary>
	public string Name { get; private set; } = string.Empty;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Chain"/> class for persistence.
	/// </summary>
	private Chain()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Chain"/> class.
	/// </summary>
	/// <param name="id">The identifier of the shop chain.</param>
	/// <param name="name">The name.</param>
	public Chain(ChainId id, string name)
		: base(id)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		Name = name;
	}
	#endregion
}
