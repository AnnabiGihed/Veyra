namespace Veyra.Domain.Features.Routines;

using Pivot.Framework.Domain.Primitives;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Guards the set of routine tasks of one account. Every write to the set changes this row, so that two writes
///               made at the same time cannot both pass the rules of the set.
/// </summary>
public sealed class RoutineList : LightweightAggregateRoot<AccountId>
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="RoutineList"/> class for the persistence layer.
	/// </summary>
	private RoutineList()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="RoutineList"/> class.
	/// </summary>
	/// <param name="accountId">The account.</param>
	private RoutineList(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the list of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The list.</returns>
	public static RoutineList Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Records that the set of tasks is about to change.
	/// </summary>
	public void Touch() => Version++;
	#endregion
}
