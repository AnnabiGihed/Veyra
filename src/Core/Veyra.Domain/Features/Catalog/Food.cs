namespace Veyra.Domain.Features.Catalog;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Represents a food people log: a shared one staff maintain, or a private one of a single person.
/// </summary>
public sealed class Food : LightweightAggregateRoot<FoodId>
{
	#region Properties
	/// <summary>
	/// Gets the person who owns a custom food; null for a shared food.
	/// </summary>
	public AccountId? OwnerAccountId { get; private set; }

	/// <summary>
	/// Gets what was recorded.
	/// </summary>
	public FoodDetails Details { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the barcode, kept apart so that it can be searched.
	/// </summary>
	public string? Barcode { get; private set; }

	/// <summary>
	/// Gets whether it is offered; a custom food is always published to its owner.
	/// </summary>
	public CatalogStatus Status { get; private set; }

	/// <summary>
	/// Gets the names in every language, kept apart so that they can be searched.
	/// </summary>
	public string SearchText { get; private set; } = string.Empty;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Food"/> class for the persistence layer.
	/// </summary>
	private Food()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Food"/> class.
	/// </summary>
	/// <param name="id">The identifier.</param>
	/// <param name="owner">The owner of a custom food.</param>
	private Food(FoodId id, AccountId? owner)
		: base(id)
	{
		OwnerAccountId = owner;
		Status = owner is null ? CatalogStatus.Draft : CatalogStatus.Published;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a shared draft or a custom food.
	/// </summary>
	/// <param name="details">What was recorded.</param>
	/// <param name="owner">The owner of a custom food, or null for a shared one.</param>
	/// <param name="id">The identifier of shipped content, or <see langword="null"/> to create one.</param>
	/// <returns>The food, or the validation failure.</returns>
	public static Result<Food> Create(FoodDetails details, AccountId? owner, FoodId? id = null)
	{
		var food = new Food(id ?? FoodId.New(), owner);
		var updated = food.Update(details);
		return updated.IsSuccess ? food : Result.Failure<Food>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the details.
	/// </summary>
	/// <param name="details">The new details.</param>
	/// <returns>Success, or the validation failure.</returns>
	public Result Update(FoodDetails details)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(CatalogErrors.FoodInvalid);
		}

		if (details.Barcode is not null && Catalog.Barcode.Create(details.Barcode).IsFailure)
		{
			return Result.Failure(CatalogErrors.BarcodeInvalid);
		}

		if (OwnerAccountId is null && Status == CatalogStatus.Published && details.Source is null)
		{
			return Result.Failure(CatalogErrors.SourceRequired);
		}

		Details = details;
		Barcode = details.Barcode;
		SearchText = details.Name.ToSearchText(details.Brand);
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Offers the shared food.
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
	/// Stops offering the food.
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
