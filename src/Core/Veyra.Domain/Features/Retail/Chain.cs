namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Primitives;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names a shop chain. The first chains are seeded with the database.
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
