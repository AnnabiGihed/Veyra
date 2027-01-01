namespace Veyra.Domain.Features.FoodTracking;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Freezes what was eaten at the moment it was logged, so that later catalogue edits change nothing.
/// </summary>
/// <param name="Source">Where it came from.</param>
/// <param name="ReferenceId">The entry, recipe or planned meal.</param>
/// <param name="Name">The name then.</param>
/// <param name="Unit">The unit of the quantity; pieces are servings for recipes.</param>
/// <param name="PerUnit">The energy and nutrients of one unit.</param>
public sealed record FoodSnapshot(FoodSource Source, Guid? ReferenceId, string Name, MeasureUnit Unit, Nutrients PerUnit)
{
	#region Constants
	/// <summary>
	/// The most characters of the food name copied into a logged entry.
	/// </summary>
	public const int MaximumNameLength = 400;
	#endregion
}
