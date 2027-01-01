namespace Veyra.Domain.Features.Catalog;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Represents an ingredient staff maintain for recipes.
/// </summary>
public sealed class Ingredient : LightweightAggregateRoot<IngredientId>
{
	#region Properties
	/// <summary>
	/// Gets what staff recorded.
	/// </summary>
	public IngredientDetails Details { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets whether it is offered.
	/// </summary>
	public CatalogStatus Status { get; private set; }

	/// <summary>
	/// Gets the names in every language, kept apart so that they can be searched.
	/// </summary>
	public string SearchText { get; private set; } = string.Empty;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Ingredient"/> class for the persistence layer.
	/// </summary>
	private Ingredient()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Ingredient"/> class.
	/// </summary>
	/// <param name="id">The identifier.</param>
	/// <param name="details">What staff recorded.</param>
	private Ingredient(IngredientId id, IngredientDetails details)
		: base(id)
	{
		Details = details;
		SearchText = details.Name.ToSearchText();
		Version = 1;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a draft.
	/// </summary>
	/// <param name="details">What staff recorded.</param>
	/// <param name="id">The identifier of shipped content, or <see langword="null"/> to create one.</param>
	/// <returns>The ingredient, or <c>Catalog.Ingredient.Invalid</c>.</returns>
	public static Result<Ingredient> Create(IngredientDetails details, IngredientId? id = null) =>
		details?.IsValid == true ? new Ingredient(id ?? IngredientId.New(), details) : Result.Failure<Ingredient>(CatalogErrors.IngredientInvalid);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the details; a published ingredient keeps its source.
	/// </summary>
	/// <param name="details">The new details.</param>
	/// <returns>Success, or the validation failure.</returns>
	public Result Update(IngredientDetails details)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(CatalogErrors.IngredientInvalid);
		}

		if (Status == CatalogStatus.Published && details.Source is null)
		{
			return Result.Failure(CatalogErrors.SourceRequired);
		}

		Details = details;
		SearchText = details.Name.ToSearchText();
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Offers the ingredient.
	/// </summary>
	/// <returns>Success, or <c>Catalog.Source.Required</c>.</returns>
	public Result Publish()
	{
		if (Details.Source is null)
		{
			return Result.Failure(CatalogErrors.SourceRequired);
		}

		Status = CatalogStatus.Published;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Stops offering the ingredient.
	/// </summary>
	/// <returns>Success, or a conflict when it was never published.</returns>
	public Result Withdraw()
	{
		if (Status != CatalogStatus.Published)
		{
			return Result.Failure(CatalogErrors.StatusInvalid, ResultExceptionType.Conflict);
		}

		Status = CatalogStatus.Withdrawn;
		Version++;
		return Result.Success();
	}
	#endregion
}
