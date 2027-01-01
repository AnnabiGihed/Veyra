namespace Veyra.Application.Features.Catalog.Seed;

using System.Security.Cryptography;
using System.Text;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Recognizes shipped content that is already stored, so that adding it again changes nothing.
/// </summary>
internal static class StarterIdentifiers
{
	#region Constants
	/// <summary>
	/// How many bytes an identifier takes from the hash.
	/// </summary>
	private const int IdentifierBytes = 16;
	#endregion

	#region Public Methods
	/// <summary>
	/// Derives the identifier of shipped content from its key, the same in every installation and at every start.
	/// </summary>
	/// <param name="kind">What it is, such as <c>recipe</c>.</param>
	/// <param name="key">The key within that kind.</param>
	/// <returns>The identifier.</returns>
	public static Guid For(string kind, string key) =>
		new(SHA256.HashData(Encoding.UTF8.GetBytes($"{kind}:{key}")).AsSpan(0, IdentifierBytes));

	/// <summary>
	/// Derives the identifier of a shipped ingredient.
	/// </summary>
	/// <param name="key">The key of the ingredient.</param>
	/// <returns>The identifier.</returns>
	public static IngredientId ForIngredient(string key) => new(For("ingredient", key));

	/// <summary>
	/// Finds the stored ingredient of every key that has one. An ingredient staff entered under the same English name
	/// counts, so that nothing is offered twice.
	/// </summary>
	/// <param name="shipped">The shipped ingredients.</param>
	/// <param name="stored">The stored ingredients.</param>
	/// <returns>The stored ingredients by key.</returns>
	public static Dictionary<string, Ingredient> Match(IReadOnlyList<SampleIngredient> shipped, IReadOnlyList<Ingredient> stored)
	{
		var byId = stored.ToDictionary(item => item.Id);
		var byName = stored.ToLookup(item => item.Details.Name.En, StringComparer.OrdinalIgnoreCase);
		return shipped
			.Select(item => (item.Key, Stored: byId.GetValueOrDefault(ForIngredient(item.Key)) ?? byName[item.Details.Name.En].FirstOrDefault()))
			.Where(match => match.Stored is not null)
			.ToDictionary(match => match.Key, match => match.Stored!, StringComparer.Ordinal); // The filter keeps matches only.
	}
	#endregion
}
