namespace Veyra.Application.Features.Accounts.Abstractions;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides who may start and keep a staff session (ADR-0016).
/// </summary>
public interface IStaffDirectory
{
	#region Methods
	/// <summary>
	/// Chooses the kind of session a sign-in may start.
	/// </summary>
	/// <param name="identity">The verified identity.</param>
	/// <returns><see cref="SessionKind.Staff"/> only for a listed subject that signed in through the admin client.</returns>
	SessionKind KindFor(VerifiedIdentity identity);

	/// <summary>
	/// Checks whether a subject is still on the staff allow list.
	/// </summary>
	/// <param name="subject">The subject.</param>
	/// <returns><see langword="true"/> when it is listed.</returns>
	bool IsListed(string subject);

	/// <summary>
	/// Checks whether a sign-in must be refused: the admin client is for staff only and creates no account for others.
	/// </summary>
	/// <param name="identity">The verified identity.</param>
	/// <returns><see langword="true"/> for a subject that is not listed and signed in through the admin client.</returns>
	bool IsRefused(VerifiedIdentity identity);

	/// <summary>
	/// Checks whether a person signed in through the web client, which is the admin client.
	/// </summary>
	/// <param name="identity">The verified identity.</param>
	/// <returns><see langword="true"/> for a configured web client; <see langword="false"/> for every client when none is configured.</returns>
	bool IsWebClient(VerifiedIdentity identity);
	#endregion
}
