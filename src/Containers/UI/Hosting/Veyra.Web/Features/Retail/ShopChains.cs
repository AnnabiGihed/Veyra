namespace Veyra.Web.Features.Retail;

using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the chains that are seeded with the database. The API offers no list of chains, so their fixed
///               identifiers are repeated here.
/// </summary>
public static class ShopChains
{
	#region Static Instances
	/// <summary>
	/// The identifier of the Colruyt chain seeded in the database.
	/// </summary>
	public static readonly Guid Colruyt = new("0193b000-0000-7000-8000-000000000001");

	/// <summary>
	/// The identifier of the Carrefour chain seeded in the database.
	/// </summary>
	public static readonly Guid Carrefour = new("0193b000-0000-7000-8000-000000000002");

	/// <summary>
	/// The choices of a chain list.
	/// </summary>
	public static readonly IReadOnlyList<Choice<Guid?>> Choices =
	[
		new(Colruyt, "Colruyt"),
		new(Carrefour, "Carrefour"),
		new(new("0193b000-0000-7000-8000-000000000003"), "Delhaize"),
		new(new("0193b000-0000-7000-8000-000000000004"), "Aldi"),
		new(new("0193b000-0000-7000-8000-000000000005"), "Lidl"),
		new(new("0193b000-0000-7000-8000-000000000006"), "Albert Heijn"),
		new(new("0193b000-0000-7000-8000-000000000007"), "Okay"),
		new(new("0193b000-0000-7000-8000-000000000008"), "Spar"),
		new(new("0193b000-0000-7000-8000-000000000009"), "Intermarché"),
		new(new("0193b000-0000-7000-8000-00000000000a"), "Jumbo"),
		new(new("0193b000-0000-7000-8000-00000000000b"), "Bio-Planet"),
		new(new("0193b000-0000-7000-8000-00000000000c"), "Alvo"),
		new(new("0193b000-0000-7000-8000-00000000000d"), "Louis Delhaize"),
	];
	#endregion

	#region Public Methods
	/// <summary>
	/// Names a chain.
	/// </summary>
	/// <param name="id">The chain, or nothing.</param>
	/// <returns>The name, an empty text without a chain or the identifier of an unknown one.</returns>
	public static string Name(Guid? id) => id is null ? string.Empty : Choices.FirstOrDefault(choice => choice.Value == id)?.Text ?? id.Value.ToString();
	#endregion
}
