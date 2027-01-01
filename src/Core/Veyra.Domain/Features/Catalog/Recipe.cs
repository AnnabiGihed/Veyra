namespace Veyra.Domain.Features.Catalog;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Represents a recipe whose published versions are immutable, shared or private to one person.
/// </summary>
public sealed class Recipe : LightweightAggregateRoot<RecipeId>
{
	#region Fields
	/// <summary>
	/// The versions, each frozen once published.
	/// </summary>
	private readonly List<RecipeVersion> versions = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the person who owns a custom recipe; null for a shared one.
	/// </summary>
	public AccountId? OwnerAccountId { get; private set; }

	/// <summary>
	/// Gets whether the recipe is offered.
	/// </summary>
	public CatalogStatus Status { get; private set; }

	/// <summary>
	/// Gets the number of the version people are offered; zero before the first publication.
	/// </summary>
	public int CurrentNumber { get; private set; }

	/// <summary>
	/// Gets every version.
	/// </summary>
	public IReadOnlyCollection<RecipeVersion> Versions => versions.AsReadOnly();

	/// <summary>
	/// Gets the newest version, which may be an unpublished draft.
	/// </summary>
	public RecipeVersion Latest => versions.MaxBy(version => version.Number)!; // A recipe is created with a version.

	/// <summary>
	/// Gets the published version on offer, or null before the first publication.
	/// </summary>
	public RecipeVersion? Current => versions.FirstOrDefault(version => version.Number == CurrentNumber);

	/// <summary>
	/// Gets the names in every language, kept apart so that they can be searched.
	/// </summary>
	public string SearchText { get; private set; } = string.Empty;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Recipe"/> class for the persistence layer.
	/// </summary>
	private Recipe()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Recipe"/> class.
	/// </summary>
	/// <param name="id">The identifier.</param>
	/// <param name="owner">The owner of a custom recipe.</param>
	private Recipe(RecipeId id, AccountId? owner)
		: base(id)
	{
		OwnerAccountId = owner;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a recipe with its first draft version.
	/// </summary>
	/// <param name="content">The content.</param>
	/// <param name="owner">The owner of a custom recipe, or null for a shared one.</param>
	/// <param name="id">The identifier of shipped content, or <see langword="null"/> to create one.</param>
	/// <returns>The recipe, or <c>Catalog.Recipe.Invalid</c>.</returns>
	public static Result<Recipe> Create(RecipeContent content, AccountId? owner, RecipeId? id = null)
	{
		if (content?.IsValid != true)
		{
			return Result.Failure<Recipe>(CatalogErrors.RecipeInvalid);
		}

		var recipe = new Recipe(id ?? RecipeId.New(), owner) { Version = 1 };
		recipe.versions.Add(new RecipeVersion(1, content));
		recipe.SearchText = content.Name.ToSearchText();
		return recipe;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Changes the draft version, or starts the next one when the newest is published.
	/// </summary>
	/// <param name="content">The content.</param>
	/// <returns>Success, or <c>Catalog.Recipe.Invalid</c>.</returns>
	public Result Edit(RecipeContent content)
	{
		if (content?.IsValid != true)
		{
			return Result.Failure(CatalogErrors.RecipeInvalid);
		}

		var latest = Latest;
		if (latest.IsPublished)
		{
			versions.Add(new RecipeVersion(latest.Number + 1, content));
		}
		else
		{
			latest.Rewrite(content);
		}

		if (CurrentNumber == 0)
		{
			SearchText = content.Name.ToSearchText();
		}

		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Publishes the newest version and offers it.
	/// </summary>
	/// <param name="ingredientStatuses">The status of every ingredient the newest version can use.</param>
	/// <returns>Success, or <c>Catalog.Recipe.IngredientUnpublished</c>.</returns>
	public Result Publish(IReadOnlyDictionary<Guid, CatalogStatus> ingredientStatuses)
	{
		ArgumentNullException.ThrowIfNull(ingredientStatuses);
		var latest = Latest;
		if (!latest.Content.AllIngredientIds().All(id => ingredientStatuses.TryGetValue(id, out var status) && status == CatalogStatus.Published))
		{
			return Result.Failure(CatalogErrors.IngredientUnpublished, ResultExceptionType.Conflict);
		}

		latest.Freeze();
		CurrentNumber = latest.Number;
		SearchText = latest.Content.Name.ToSearchText();
		Status = CatalogStatus.Published;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Stops offering the recipe.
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
