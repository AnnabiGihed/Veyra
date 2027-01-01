namespace Veyra.Web.Features.AccountDeletion;

using System.Net;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Pivot.Framework.Authentication.Google.Browser;
using Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts and carries out the deletion of an account from the public web page. Nothing is deleted before the
///               person posts the confirmation.
/// </summary>
public static class AccountDeletionEndpoints
{
	#region Constants
	/// <summary>
	/// The form field that says which button was used.
	/// </summary>
	public const string DecisionField = "decision";

	/// <summary>
	/// The value of the button that deletes.
	/// </summary>
	public const string DeleteDecision = "delete";

	/// <summary>
	/// The rate limit of the start, counted per client address and apart from the staff sign-in: the page is public, and
	/// whoever uses it up must not stop staff from signing in.
	/// </summary>
	public const string DeletionPolicy = "account-deletion";
	#endregion

	#region Public Methods
	/// <summary>
	/// Maps the start and the confirmation.
	/// </summary>
	/// <param name="endpoints">The routes.</param>
	/// <param name="isConfigured">Whether Google sign-in is configured.</param>
	/// <returns>The same routes.</returns>
	public static IEndpointRouteBuilder MapAccountDeletion(this IEndpointRouteBuilder endpoints, bool isConfigured)
	{
		ArgumentNullException.ThrowIfNull(endpoints);
		var start = isConfigured
			? endpoints.MapGet(DeletionAttempt.StartPath, ChallengeAsync)
			: endpoints.MapGet(DeletionAttempt.StartPath, () => Results.Redirect("/not-configured"));
		start.AllowAnonymous().RequireRateLimiting(DeletionPolicy);
		endpoints.MapPost(DeletionAttempt.DeletePath, DecideAsync).AllowAnonymous();
		return endpoints;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Asks the API for a deletion challenge and sends the browser to Google with it as the nonce.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <param name="api">The anonymous endpoints of the API.</param>
	/// <returns>The redirect to Google, or back to the page.</returns>
	private static async Task<IResult> ChallengeAsync(HttpContext context, SessionClient api)
	{
		var challenge = await api.CreateDeletionChallengeAsync(context.Connection.RemoteIpAddress, context.RequestAborted).ConfigureAwait(false);
		if (challenge is not { IsSuccess: true, Value: { } issued })
		{
			return Results.Redirect(DeletionAttempt.PageWith(DeletionProblem.SignIn));
		}

		ApiNonceProtocolValidator.Use(context, issued.Nonce);
		return Results.Challenge(DeletionAttempt.CreateChallengeProperties(), [GoogleBrowserAuthenticationDefaults.OidcScheme]);
	}

	/// <summary>
	/// Carries out the decision of the confirmation page. Both decisions end the attempt that the page shows; a page that
	/// shows another attempt than the one this browser holds changes nothing.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <param name="antiforgery">Checks that the form of this site sent the request.</param>
	/// <param name="api">The anonymous endpoints of the API.</param>
	/// <param name="runs">The decisions that attempts already took.</param>
	/// <returns>The next page, or a refusal of a forged request.</returns>
	private static async Task<IResult> DecideAsync(HttpContext context, IAntiforgery antiforgery, SessionClient api, DeletionRuns runs)
	{
		if (!await antiforgery.IsRequestValidAsync(context).ConfigureAwait(false))
		{
			return Results.BadRequest();
		}

		context.Response.Headers.CacheControl = "no-store";
		var form = await context.Request.ReadFormAsync(context.RequestAborted).ConfigureAwait(false);
		var held = (await context.AuthenticateAsync(DeletionAttempt.Scheme).ConfigureAwait(false)).Principal;
		if (held is not null && !DeletionAttempt.IsNamedBy(held, form[DeletionAttempt.AttemptField].ToString()))
		{
			// The cookie may belong to a later sign-in that another tab shows, so it is left alone.
			return Results.Redirect(DeletionAttempt.PageWith(DeletionProblem.Replaced));
		}

		await context.SignOutAsync(DeletionAttempt.Scheme).ConfigureAwait(false);
		var isDeletion = string.Equals(form[DecisionField], DeleteDecision, StringComparison.Ordinal);
		if (held?.FindFirst(DeletionAttempt.AttemptClaim)?.Value is not { } attempt || held.FindFirst(DeletionAttempt.IdTokenClaim)?.Value is not { } idToken)
		{
			return Results.Redirect(DeletionAttempt.PageWith(isDeletion ? DeletionProblem.Expired : DeletionProblem.Cancelled));
		}

		// The first decision counts. A deletion that is on its way can no longer be cancelled, so its outcome is the answer.
		// The call goes on when the person leaves the page: a half-sent deletion would leave the outcome unknown.
		Task<HttpStatusCode?>? sent;
		if (isDeletion)
		{
			runs.TryRun(attempt, () => api.DeleteAccountByIdentityAsync(idToken, context.Connection.RemoteIpAddress, CancellationToken.None), out sent);
		}
		else
		{
			runs.TryCancel(attempt, out sent);
		}

		return Results.Redirect(sent is null ? DeletionAttempt.PageWith(DeletionProblem.Cancelled) : PageAfter(await sent.ConfigureAwait(false)));
	}

	/// <summary>
	/// Chooses the page that follows the answer of the API.
	/// </summary>
	/// <param name="status">The status, or <see langword="null"/> without an answer.</param>
	/// <returns>The local address.</returns>
	private static string PageAfter(HttpStatusCode? status) => status switch
	{
		HttpStatusCode.NoContent => DeletionAttempt.DonePath,
		HttpStatusCode.Unauthorized => DeletionAttempt.PageWith(DeletionProblem.Expired),
		_ => DeletionAttempt.PageWith(DeletionProblem.Unconfirmed),
	};
	#endregion
}
