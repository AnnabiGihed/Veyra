namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Primitives;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the one weight goal of an account. Every change gets a new revision, so that a proposal made before it
///               is recognised as stale.
/// </summary>
public sealed class WeightGoal : LightweightAggregateRoot<AccountId>
{
	#region Properties
	/// <summary>
	/// Gets the direction.
	/// </summary>
	public WeightGoalKind Kind { get; private set; }

	/// <summary>
	/// Gets the wanted weight.
	/// </summary>
	public decimal? TargetWeightKg { get; private set; }

	/// <summary>
	/// Gets the wanted date.
	/// </summary>
	public DateOnly? TargetDate { get; private set; }

	/// <summary>
	/// Gets the weight when the goal was set.
	/// </summary>
	public decimal StartWeightKg { get; private set; }

	/// <summary>
	/// Gets the date the goal was set.
	/// </summary>
	public DateOnly StartedOn { get; private set; }

	/// <summary>
	/// Gets the identifier of this content.
	/// </summary>
	public Guid Revision { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="WeightGoal"/> class for the persistence layer.
	/// </summary>
	private WeightGoal()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="WeightGoal"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private WeightGoal(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates an empty goal that still has to be set.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The goal.</returns>
	public static WeightGoal Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Sets the goal. The caller checks feasibility first.
	/// </summary>
	/// <param name="details">The goal.</param>
	public void Set(WeightGoalDetails details)
	{
		ArgumentNullException.ThrowIfNull(details);
		Kind = details.Kind;
		TargetWeightKg = details.TargetWeightKg;
		TargetDate = details.TargetDate;
		StartWeightKg = details.StartWeightKg;
		StartedOn = details.StartedOn;
		Revision = Guid.CreateVersion7();
		Version++;
	}

	/// <summary>
	/// Gives the goal as one value.
	/// </summary>
	/// <returns>The details.</returns>
	public WeightGoalDetails ToDetails() => new(Kind, TargetWeightKg, TargetDate, StartWeightKg, StartedOn);
	#endregion
}
