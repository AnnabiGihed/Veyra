namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a Google ID token for a sign-in.
/// </summary>
/// <param name="IdToken">The ID token that Google issued for the challenge.</param>
public sealed record CreateSessionRequest(
	string IdToken)
{
	#region Overrides
	/// <summary>
	/// Describes the value without any token, so that logs never carry one.
	/// </summary>
	/// <returns>The type name only.</returns>
	public override string ToString() => nameof(CreateSessionRequest);
	#endregion
}
