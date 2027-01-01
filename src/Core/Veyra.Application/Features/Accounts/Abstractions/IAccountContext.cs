namespace Veyra.Application.Features.Accounts.Abstractions;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives use cases the signed-in account from the verified session, so that no request can name another
///               account.
/// </summary>
public interface IAccountContext
{
	#region Properties
	/// <summary>
	/// Gets the signed-in account.
	/// </summary>
	/// <exception cref="InvalidOperationException">Nobody is signed in; the authorization policy prevents this on every private endpoint.</exception>
	AccountId AccountId { get; }

	/// <summary>
	/// Gets the family of the device session of the request.
	/// </summary>
	/// <exception cref="InvalidOperationException">Nobody is signed in.</exception>
	Guid SessionFamilyId { get; }
	#endregion
}
