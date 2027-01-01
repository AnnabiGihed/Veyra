namespace Veyra.Web.Features.Authentication;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Pivot.Framework.Authentication.Google.Browser;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts and ends the sign-in of a staff member.
/// </summary>
public static class SignInEndpoints
{
	#region Constants
	/// <summary>
	/// The path that starts a sign-in.
	/// </summary>
	public const string SignInPath = "/signin";

	/// <summary>
	/// The page after a sign-out.
	/// </summary>
	public const string SignedOutPath = "/signed-out";

	/// <summary>
	/// The path that ends a sign-in.
	/// </summary>
	public const string SignOutPath = "/signout";

	/// <summary>
	/// The rate limit of the sign-in path, counted per client address.
	/// </summary>
	public const string SignInPolicy = "sign-in";
	#endregion

	#region Public Methods
	/// <summary>
	/// Maps the two paths.
	/// </summary>
	/// <param name="endpoints">The routes.</param>
	/// <param name="isConfigured">Whether Google sign-in is configured.</param>
	/// <returns>The same routes.</returns>
	public static IEndpointRouteBuilder MapStaffSignIn(this IEndpointRouteBuilder endpoints, bool isConfigured)
	{
		ArgumentNullException.ThrowIfNull(endpoints);
		var signIn = isConfigured
			? endpoints.MapGet(SignInPath, ChallengeAsync)
			: endpoints.MapGet(SignInPath, () => Results.Redirect("/not-configured"));
		signIn.AllowAnonymous().RequireRateLimiting(SignInPolicy);
		endpoints.MapPost(SignOutPath, SignOutAsync);
		return endpoints;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Asks the API for a challenge and sends the browser to Google with it as the nonce.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <param name="api">The sign-in endpoints of the API.</param>
	/// <param name="returnUrl">The local page to show afterwards.</param>
	/// <returns>The redirect to Google, or to the failure page.</returns>
	private static async Task<IResult> ChallengeAsync(HttpContext context, SessionClient api, string? returnUrl)
	{
		var challenge = await api.CreateChallengeAsync(context.Connection.RemoteIpAddress, context.RequestAborted).ConfigureAwait(false);
		if (challenge is not { IsSuccess: true, Value: { } issued })
		{
			return Results.Redirect(StaffAdmission.RefusedPath);
		}

		ApiNonceProtocolValidator.Use(context, issued.Nonce);
		var properties = new AuthenticationProperties { RedirectUri = IsLocal(returnUrl) ? returnUrl : "/" };
		return Results.Challenge(properties, [GoogleBrowserAuthenticationDefaults.OidcScheme]);
	}

	/// <summary>
	/// Checks that an address stays on this site.
	/// </summary>
	/// <param name="url">The address.</param>
	/// <returns><see langword="true"/> for a path of this site.</returns>
	private static bool IsLocal(string? url) =>
		url is ['/', ..] && !url.StartsWith("//", StringComparison.Ordinal) && !url.Contains('\\', StringComparison.Ordinal)

			// Browsers drop tabs and line breaks from an address, which can turn a path into another host.
			&& !url.Any(char.IsControl);

	/// <summary>
	/// Ends the session at the API, forgets it and removes the cookie.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <param name="antiforgery">Checks that the form of this site sent the request.</param>
	/// <param name="tokens">Gives the token that ends the session.</param>
	/// <param name="sessions">The staff sessions.</param>
	/// <returns>The redirect to the signed-out page, or a refusal of a forged request.</returns>
	private static async Task<IResult> SignOutAsync(HttpContext context, IAntiforgery antiforgery, StaffTokenService tokens, IStaffSessionStore sessions)
	{
		if (!await antiforgery.IsRequestValidAsync(context).ConfigureAwait(false))
		{
			return Results.BadRequest();
		}

		if (context.User.FindFirst(StaffClaims.SessionKey)?.Value is { } key)
		{
			// An open page of this session would otherwise go to the sign-in, cancel this request and end up at Google.
			sessions.Find(key)?.MarkSigningOut();

			// Closing the tab must not leave the API session alive, so the call does not end with the request.
			await tokens.EndAsync(key, CancellationToken.None).ConfigureAwait(false);
		}

		await context.SignOutAsync(GoogleBrowserAuthenticationDefaults.CookieScheme).ConfigureAwait(false);
		return Results.Redirect(SignedOutPath);
	}
	#endregion
}
