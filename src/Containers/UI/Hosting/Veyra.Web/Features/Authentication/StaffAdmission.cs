namespace Veyra.Web.Features.Authentication;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Veyra.Web.Features.AccountDeletion;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides whether a verified Google sign-in gets a session of the back office: the API must accept the ID
///               token and let the new session use an admin endpoint. The sign-in cookie names the server-side session and
///               carries no token.
/// </summary>
public static class StaffAdmission
{
	#region Constants
	/// <summary>
	/// The page of a refused sign-in.
	/// </summary>
	public const string RefusedPath = "/signin-failed";

	/// <summary>
	/// The request item that holds the ID token between the two events of the handler.
	/// </summary>
	private const string IdTokenItem = "Veyra.IdToken";
	#endregion

	#region Public Methods
	/// <summary>
	/// Keeps the ID token of a validated sign-in for the admission, without storing it anywhere else.
	/// </summary>
	/// <param name="context">The validated token.</param>
	/// <returns>A completed task.</returns>
	public static Task CaptureIdTokenAsync(TokenValidatedContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		context.HttpContext.Items[IdTokenItem] = context.TokenEndpointResponse?.IdToken;
		return Task.CompletedTask;
	}

	/// <summary>
	/// Admits a staff member or refuses the sign-in before any cookie is issued. A sign-in started to delete an account goes
	/// to the confirmation instead and admits nobody.
	/// </summary>
	/// <param name="context">The verified ticket.</param>
	/// <returns>A task that completes when the person was admitted, refused or sent to the confirmation.</returns>
	public static async Task AdmitAsync(TicketReceivedContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (DeletionAttempt.IsDeletion(context.Properties))
		{
			await DeletionAttempt.HoldAsync(context).ConfigureAwait(false);
			return;
		}

		var services = context.HttpContext.RequestServices;
		var api = services.GetRequiredService<SessionClient>();
		var tokens = await ExchangeAsync(api, context).ConfigureAwait(false);
		if (tokens is null)
		{
			context.Response.Redirect(RefusedPath);
			context.HandleResponse();
			return;
		}

		var key = services.GetRequiredService<IStaffSessionStore>().Add(tokens, context.HttpContext.Connection.RemoteIpAddress);
		var name = context.Principal?.FindFirst("email")?.Value ?? "staff";
		var identity = new ClaimsIdentity(
			[new Claim(ClaimTypes.Name, name), new Claim(ClaimTypes.Role, StaffClaims.StaffRole), new Claim(StaffClaims.SessionKey, key)],
			context.Scheme.Name);
		context.Principal = new ClaimsPrincipal(identity);
		context.Properties ??= new AuthenticationProperties();
		context.Properties.IsPersistent = false;
		context.Properties.AllowRefresh = false;
		context.Properties.ExpiresUtc = services.GetRequiredService<TimeProvider>().GetUtcNow() + StaffSessionStore.Lifetime;
	}

	/// <summary>
	/// Gets the ID token that <see cref="CaptureIdTokenAsync"/> kept for this request.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <returns>The token, or <see langword="null"/> without one.</returns>
	public static string? FindIdToken(HttpContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return context.Items[IdTokenItem] as string;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gets an API session for a staff member. A session of anybody else is ended again.
	/// </summary>
	/// <param name="api">The sign-in endpoints.</param>
	/// <param name="context">The verified ticket.</param>
	/// <returns>The tokens, or <see langword="null"/> when the person may not sign in.</returns>
	private static async Task<SessionTokens?> ExchangeAsync(SessionClient api, TicketReceivedContext context)
	{
		var cancellationToken = context.HttpContext.RequestAborted;
		var visitor = context.HttpContext.Connection.RemoteIpAddress;
		if (FindIdToken(context.HttpContext) is not { } idToken)
		{
			return null;
		}

		var created = await api.CreateAsync(idToken, visitor, cancellationToken).ConfigureAwait(false);
		if (created is not { IsSuccess: true, Value: { } tokens })
		{
			return null;
		}

		if (await api.IsStaffAsync(tokens.AccessToken, visitor, cancellationToken).ConfigureAwait(false))
		{
			return tokens;
		}

		await api.DeleteAsync(tokens.AccessToken, visitor, cancellationToken).ConfigureAwait(false);
		return null;
	}
	#endregion
}
