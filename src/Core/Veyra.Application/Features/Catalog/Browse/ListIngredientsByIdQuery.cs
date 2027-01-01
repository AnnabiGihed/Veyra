namespace Veyra.Application.Features.Catalog.Browse;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads published ingredients by their identifiers, to name what another record refers to.
/// </summary>
/// <param name="Ids">The ingredients.</param>
public sealed record ListIngredientsByIdQuery(IReadOnlyList<Guid> Ids) : IQuery<IReadOnlyList<IngredientSummaryView>>
{
	#region Constants
	/// <summary>
	/// The most ingredients of one request.
	/// </summary>
	public const int MaximumIds = 100;
	#endregion
}
