namespace Veyra.Domain.Features.Meals;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Represents one revision of the meals of one person for one week.
/// </summary>
public sealed class MealPlan : LightweightAggregateRoot<MealPlanId>
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;
	#endregion

	#region Fields
	/// <summary>
	/// The meals of this revision.
	/// </summary>
	private readonly List<MealSlot> slots = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the first day of the week.
	/// </summary>
	public DateOnly Monday { get; private set; }

	/// <summary>
	/// Gets the revision of the week, from 1.
	/// </summary>
	public int Revision { get; private set; }

	/// <summary>
	/// Gets the revision that was in force when this one was made, zero without one.
	/// </summary>
	public int BasedOnRevision { get; private set; }

	/// <summary>
	/// Gets where the revision stands.
	/// </summary>
	public MealPlanStatus Status { get; private set; }

	/// <summary>
	/// Gets the mark of the inputs.
	/// </summary>
	public string InputMark { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the planner seed.
	/// </summary>
	public int Seed { get; private set; }

	/// <summary>
	/// Gets the health policy version.
	/// </summary>
	public string PolicyVersion { get; private set; } = string.Empty;

	/// <summary>
	/// Gets a value indicating whether that policy was reviewed.
	/// </summary>
	public bool IsReviewed { get; private set; }

	/// <summary>
	/// Gets when the revision was made.
	/// </summary>
	public DateTimeOffset CreatedAtUtc { get; private set; }

	/// <summary>
	/// Gets the meals.
	/// </summary>
	public IReadOnlyCollection<MealSlot> Slots => slots.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="MealPlan"/> class for the persistence layer.
	/// </summary>
	private MealPlan()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="MealPlan"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private MealPlan(AccountId accountId)
		: base(MealPlanId.New())
	{
		AccountId = accountId;
		Version = 1;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a revision; a meal keeps the stable identifier it had on the same day in the predecessor.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="draft">What it is made of.</param>
	/// <param name="revision">The revision number.</param>
	/// <param name="predecessor">The revision it follows.</param>
	/// <param name="status">Proposed or active.</param>
	/// <param name="now">The time.</param>
	/// <returns>The revision.</returns>
	public static MealPlan Create(AccountId accountId, MealPlanDraft draft, int revision, MealPlan? predecessor, MealPlanStatus status, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(draft);
		var plan = new MealPlan(accountId)
		{
			Monday = draft.Monday,
			Revision = revision,
			BasedOnRevision = predecessor?.Revision ?? 0,
			Status = status,
			InputMark = draft.InputMark,
			Seed = draft.Seed,
			PolicyVersion = draft.PolicyVersion,
			IsReviewed = draft.IsReviewed,
			CreatedAtUtc = now,
		};
		var stable = predecessor?.slots.ToDictionary(slot => (slot.Meal.Date, slot.Meal.Kind), slot => slot.StableId) ?? [];
		plan.slots.AddRange(draft.Meals.Select(meal =>
			new MealSlot(stable.TryGetValue((meal.Date, meal.Kind), out var known) ? known : Guid.CreateVersion7(), meal)));
		if (status == MealPlanStatus.Active)
		{
			plan.RaiseActivated(now);

			// A new revision starts at version one; the event is not a change of it.
			plan.Version = 1;
		}

		return plan;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Lists the meals in date and meal order.
	/// </summary>
	/// <returns>The meals.</returns>
	public IReadOnlyList<PlannedMeal> Meals() => [.. slots.Select(slot => slot.Meal).OrderBy(meal => meal.Date).ThenBy(meal => meal.Kind)];

	/// <summary>
	/// Puts an open proposal in force.
	/// </summary>
	/// <param name="expectedVersion">The version the person saw.</param>
	/// <param name="currentMark">The mark of the inputs now.</param>
	/// <param name="active">The revision of the week in force now.</param>
	/// <param name="today">Today where the person lives.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, or a conflict.</returns>
	public Result Confirm(int expectedVersion, string currentMark, MealPlan? active, DateOnly today, DateTimeOffset now)
	{
		if (Status != MealPlanStatus.Proposed)
		{
			return Result.Failure(MealPlanErrors.NotProposed, ResultExceptionType.Conflict);
		}

		if (expectedVersion != Version)
		{
			return Result.Failure(MealPlanErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var stillFits = CheckStillFits(active, today);
		if (stillFits.IsFailure)
		{
			return stillFits;
		}

		if (!string.Equals(currentMark, InputMark, StringComparison.Ordinal))
		{
			return Result.Failure(MealPlanErrors.InputsChanged, ResultExceptionType.Conflict);
		}

		Status = MealPlanStatus.Active;

		// Raising the event counts the change.
		RaiseActivated(now);
		return Result.Success();
	}

	/// <summary>
	/// Retires the revision.
	/// </summary>
	public void Supersede()
	{
		Status = MealPlanStatus.Superseded;
		Version++;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Announces that the revision is in force.
	/// </summary>
	/// <param name="now">The current time.</param>
	private void RaiseActivated(DateTimeOffset now) =>
		RaiseDomainEvent(new MealPlanActivatedDomainEvent(Guid.CreateVersion7(), now.UtcDateTime, AccountId.Value, Id.Value));

	/// <summary>
	/// Lists what a plan says about the days gone by.
	/// </summary>
	/// <param name="plan">The plan, when there is one.</param>
	/// <param name="today">Today where the person lives.</param>
	/// <returns>The meals before today.</returns>
	private static IEnumerable<(DateOnly Date, MealKind Kind, SlotState State, Guid? RecipeId, int Version, int Servings, int Cooked)> Before(
		MealPlan? plan,
		DateOnly today) =>
		plan?.Meals()
			.Where(meal => meal.Date < today)
			.Select(meal => (meal.Date, meal.Kind, meal.State, meal.RecipeId, meal.RecipeVersion, meal.Servings, meal.CookedServings)) ?? [];

	/// <summary>
	/// Refuses a proposal that the week has moved past: a week gone by, another plan in force, or days gone by that it would rewrite.
	/// </summary>
	/// <param name="active">The revision in force.</param>
	/// <param name="today">Today where the person lives.</param>
	/// <returns>Success, or the conflict.</returns>
	private Result CheckStillFits(MealPlan? active, DateOnly today)
	{
		if (Monday.AddDays(DaysPerWeek - 1) < today)
		{
			return Result.Failure(MealPlanErrors.PastWeek, ResultExceptionType.Conflict);
		}

		if ((active?.Revision ?? 0) != BasedOnRevision)
		{
			return Result.Failure(MealPlanErrors.ActivePlanChanged, ResultExceptionType.Conflict);
		}

		return Before(this, today).SequenceEqual(Before(active, today))
			? Result.Success()
			: Result.Failure(MealPlanErrors.DaysPassed, ResultExceptionType.Conflict);
	}
	#endregion
}
