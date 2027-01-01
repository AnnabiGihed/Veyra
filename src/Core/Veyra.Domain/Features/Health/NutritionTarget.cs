namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A dated nutrition target. It becomes active only by an explicit confirmation and is never edited.
/// </summary>
public sealed class NutritionTarget : LightweightAggregateRoot<NutritionTargetId>
{
	#region Fields
	/// <summary>
	/// The codes behind <see cref="Reasons"/>.
	/// </summary>
	private readonly List<TargetReason> reasons = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the date the target counts from.
	/// </summary>
	public DateOnly EffectiveDate { get; private set; }

	/// <summary>
	/// Gets the intake in kilocalories.
	/// </summary>
	public int Kcal { get; private set; }

	/// <summary>
	/// Gets the protein in grams.
	/// </summary>
	public int ProteinGrams { get; private set; }

	/// <summary>
	/// Gets the water in millilitres.
	/// </summary>
	public int WaterMl { get; private set; }

	/// <summary>
	/// Gets what determined the values.
	/// </summary>
	public TargetOrigin Origin { get; private set; }

	/// <summary>
	/// Gets the version of the policy used.
	/// </summary>
	public string PolicyVersion { get; private set; } = string.Empty;

	/// <summary>
	/// Gets a value indicating whether that policy was approved.
	/// </summary>
	public bool IsReviewed { get; private set; }

	/// <summary>
	/// Gets the instant of the proposal.
	/// </summary>
	public DateTimeOffset ProposedAtUtc { get; private set; }

	/// <summary>
	/// Gets the instant of the confirmation or rejection.
	/// </summary>
	public DateTimeOffset? DecidedAtUtc { get; private set; }

	/// <summary>
	/// Gets the state.
	/// </summary>
	public TargetStatus Status { get; private set; }

	/// <summary>
	/// Gets the version of the profile used.
	/// </summary>
	public int ProfileVersion { get; private set; }

	/// <summary>
	/// Gets the weight entry used.
	/// </summary>
	public Guid WeightEntryId { get; private set; }

	/// <summary>
	/// Gets the goal revision used.
	/// </summary>
	public Guid? GoalRevision { get; private set; }

	/// <summary>
	/// Gets the guidance revisions used.
	/// </summary>
	public string GuidanceMark { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the reason codes.
	/// </summary>
	public IReadOnlyCollection<TargetReason> Reasons => reasons.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="NutritionTarget"/> class for the persistence layer.
	/// </summary>
	private NutritionTarget()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="NutritionTarget"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private NutritionTarget(AccountId accountId)
		: base(NutritionTargetId.New())
	{
		AccountId = accountId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates a proposal from an eligible candidate.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="candidate">The calculated candidate.</param>
	/// <param name="inputs">The inputs used.</param>
	/// <param name="date">The date the target would count from.</param>
	/// <param name="now">The moment of the proposal.</param>
	/// <returns>The proposal.</returns>
	/// <exception cref="ArgumentException">The candidate holds no numbers.</exception>
	public static NutritionTarget Propose(AccountId accountId, TargetCandidate candidate, TargetInputs inputs, DateOnly date, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(candidate);
		ArgumentNullException.ThrowIfNull(inputs);
		var values = candidate.Values ?? throw new ArgumentException("A proposal needs numbers.", nameof(candidate));
		var target = new NutritionTarget(accountId)
		{
			EffectiveDate = date,
			Kcal = values.Kcal,
			ProteinGrams = values.ProteinGrams,
			WaterMl = values.WaterMl,
			Origin = inputs.GuidanceMark.Length == 0 ? TargetOrigin.Calculated : TargetOrigin.Professional,
			PolicyVersion = candidate.PolicyVersion,
			IsReviewed = candidate.IsReviewed,
			ProposedAtUtc = now,
			ProfileVersion = inputs.ProfileVersion,
			WeightEntryId = inputs.WeightEntryId,
			GoalRevision = inputs.GoalRevision,
			GuidanceMark = inputs.GuidanceMark,
			Version = 1,
		};
		target.reasons.AddRange(candidate.Reasons);
		return target;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Activates the proposal when nothing it was made from changed.
	/// </summary>
	/// <param name="current">The inputs as they are now.</param>
	/// <param name="date">The date the target counts from.</param>
	/// <param name="now">The moment of confirmation.</param>
	/// <returns>Success, or a conflict when already decided or stale.</returns>
	public Result Confirm(TargetInputs current, DateOnly date, DateTimeOffset now)
	{
		if (Status != TargetStatus.Proposed)
		{
			return Result.Failure(NutritionTargetErrors.NotProposed, ResultExceptionType.Conflict);
		}

		if (current != new TargetInputs(ProfileVersion, WeightEntryId, GoalRevision, GuidanceMark))
		{
			return Result.Failure(NutritionTargetErrors.InputsChanged, ResultExceptionType.Conflict);
		}

		EffectiveDate = date;
		Decide(TargetStatus.Active, now);
		return Result.Success();
	}

	/// <summary>
	/// Refuses the proposal.
	/// </summary>
	/// <param name="now">The moment.</param>
	/// <returns>Success, or a conflict when already decided.</returns>
	public Result Reject(DateTimeOffset now)
	{
		if (Status != TargetStatus.Proposed)
		{
			return Result.Failure(NutritionTargetErrors.NotProposed, ResultExceptionType.Conflict);
		}

		Decide(TargetStatus.Rejected, now);
		return Result.Success();
	}

	/// <summary>
	/// Replaces an active target or an open proposal by a newer one.
	/// </summary>
	/// <param name="now">The moment.</param>
	public void Supersede(DateTimeOffset now) => Decide(TargetStatus.Superseded, now);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records a decision.
	/// </summary>
	/// <param name="status">The new state.</param>
	/// <param name="now">The moment.</param>
	private void Decide(TargetStatus status, DateTimeOffset now)
	{
		Status = status;
		DecidedAtUtc = now;
		Version++;
	}
	#endregion
}
