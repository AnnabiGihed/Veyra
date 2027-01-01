namespace Veyra.Domain.Features.Shopping;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the shopping choices of a person, one record per account.
/// </summary>
public sealed class ShoppingPreferences : LightweightAggregateRoot<AccountId>
{
	#region Properties
	/// <summary>
	/// Gets the choices.
	/// </summary>
	public ShoppingPreferenceDetails Details { get; private set; } = ShoppingPreferenceDetails.Default;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingPreferences"/> class for persistence.
	/// </summary>
	private ShoppingPreferences()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="ShoppingPreferences"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	private ShoppingPreferences(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Starts with the default choices.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <returns>The preferences.</returns>
	public static ShoppingPreferences Create(AccountId accountId) => new(accountId);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the choices.
	/// </summary>
	/// <param name="details">The choices.</param>
	/// <param name="expectedVersion">The version that was read; 0 before the first save.</param>
	/// <returns>Success, <c>Shopping.Preferences.Invalid</c> or <c>Shopping.Preferences.VersionMismatch</c> (conflict).</returns>
	public Result Update(ShoppingPreferenceDetails details, int expectedVersion)
	{
		if (details?.IsValid != true)
		{
			return Result.Failure(ShoppingErrors.PreferencesInvalid);
		}

		if (expectedVersion != Version)
		{
			return Result.Failure(ShoppingErrors.PreferencesVersionMismatch, ResultExceptionType.Conflict);
		}

		Details = details;
		Version++;
		return Result.Success();
	}
	#endregion
}
