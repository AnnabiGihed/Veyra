namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the Google account picker returned.
/// </summary>
/// <param name="IdToken">The identity token bound to the nonce, or null.</param>
/// <param name="Failure">Why there is no token.</param>
public sealed record GoogleIdentity(string? IdToken, SignInFailure Failure);
