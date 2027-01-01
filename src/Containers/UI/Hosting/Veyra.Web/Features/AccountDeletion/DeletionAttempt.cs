namespace Veyra.Web.Features.AccountDeletion;

using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a deletion from the Google sign-in to the confirmation, in an encrypted cookie of its own scheme
///               that opens no page of the back office (ADR-0020).
/// </summary>
public static class DeletionAttempt
{
	#region Constants
	/// <summary>
	/// The page that explains the deletion and starts it.
	/// </summary>
	public const string PagePath = "/account-deletion";

	/// <summary>
	/// The path that sends the browser to Google.
	/// </summary>
	public const string StartPath = "/account-deletion/start";

	/// <summary>
	/// The page that asks for the confirmation.
	/// </summary>
	public const string ConfirmPath = "/account-deletion/confirm";

	/// <summary>
	/// The path that receives the confirmation or the cancellation.
	/// </summary>
	public const string DeletePath = "/account-deletion/delete";

	/// <summary>
	/// The page after a deletion.
	/// </summary>
	public const string DonePath = "/account-deletion/done";

	/// <summary>
	/// The scheme of the cookie; the default scheme never reads it.
	/// </summary>
	public const string Scheme = "veyra-account-deletion";

	/// <summary>
	/// The claim that holds the ID token.
	/// </summary>
	public const string IdTokenClaim = "veyra:id_token";

	/// <summary>
	/// The claim that holds the e-mail address of the Google account.
	/// </summary>
	public const string EmailClaim = "email";

	/// <summary>
	/// The claim that tells one attempt of a browser from the next.
	/// </summary>
	public const string AttemptClaim = "veyra:attempt";

	/// <summary>
	/// The form field that names the attempt a confirmation page shows.
	/// </summary>
	public const string AttemptField = "attempt";

	/// <summary>
	/// The bytes of randomness in the identifier of an attempt.
	/// </summary>
	private const int AttemptBytes = 32;

	/// <summary>
	/// The key that marks a Google sign-in as a deletion in its protected state.
	/// </summary>
	private const string MarkKey = "veyra.account-deletion";

	/// <summary>
	/// The name of the cookie; the prefix makes browsers require a secure cookie for this host alone.
	/// </summary>
	private const string CookieName = "__Host-veyra-deletion";
	#endregion

	#region Static Instances
	/// <summary>
	/// The time a person has to confirm.
	/// </summary>
	public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);
	#endregion

	#region Public Methods
	/// <summary>
	/// Describes the Google sign-in of a deletion. Google always asks which account, because the browser may be signed in to
	/// the account of somebody else.
	/// </summary>
	/// <returns>The marked properties.</returns>
	public static AuthenticationProperties CreateChallengeProperties()
	{
		var properties = new OpenIdConnectChallengeProperties { Prompt = "select_account", RedirectUri = ConfirmPath };
		properties.Items[MarkKey] = bool.TrueString;
		return properties;
	}

	/// <summary>
	/// Checks whether a Google sign-in was started to delete an account.
	/// </summary>
	/// <param name="properties">The protected state of the sign-in, when Google sent it back.</param>
	/// <returns><see langword="true"/> for a deletion.</returns>
	public static bool IsDeletion(AuthenticationProperties? properties) => properties?.Items.ContainsKey(MarkKey) == true;

	/// <summary>
	/// Holds the proof of a completed Google sign-in until the person confirms. It ends the sign-in, so that no session of
	/// the back office and no session of the API starts.
	/// </summary>
	/// <param name="context">The verified ticket.</param>
	/// <returns>A task that completes when the response is set.</returns>
	public static async Task HoldAsync(TicketReceivedContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var email = context.Principal?.FindFirst(EmailClaim)?.Value;
		var idToken = StaffAdmission.FindIdToken(context.HttpContext);
		context.HandleResponse();
		if (email is null || idToken is null)
		{
			context.Response.Redirect(PageWith(DeletionProblem.SignIn));
			return;
		}

		var attempt = Convert.ToHexString(RandomNumberGenerator.GetBytes(AttemptBytes));
		var identity = new ClaimsIdentity([new Claim(EmailClaim, email), new Claim(IdTokenClaim, idToken), new Claim(AttemptClaim, attempt)], Scheme);
		await context.HttpContext.SignInAsync(Scheme, new ClaimsPrincipal(identity)).ConfigureAwait(false);
		context.Response.Redirect(ConfirmPath);
	}

	/// <summary>
	/// Checks that a confirmation page shows the attempt that the browser holds. The comparison takes the same time however
	/// much of the identifier is right.
	/// </summary>
	/// <param name="held">The attempt of the cookie.</param>
	/// <param name="named">The identifier that the form sent; empty when it sent none.</param>
	/// <returns><see langword="true"/> only for the same attempt.</returns>
	public static bool IsNamedBy(ClaimsPrincipal held, string named)
	{
		ArgumentNullException.ThrowIfNull(held);
		ArgumentNullException.ThrowIfNull(named);
		return held.FindFirst(AttemptClaim)?.Value is { } own
			&& CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(own), Encoding.UTF8.GetBytes(named));
	}

	/// <summary>
	/// Builds the address of the first page with the reason why nothing happened.
	/// </summary>
	/// <param name="problem">The reason.</param>
	/// <returns>The local address.</returns>
	public static string PageWith(DeletionProblem problem) => $"{PagePath}?problem={problem}";

	/// <summary>
	/// Sets the cookie: five minutes, never extended.
	/// </summary>
	/// <param name="options">The cookie options.</param>
	public static void ConfigureCookie(CookieAuthenticationOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		options.Cookie.Name = CookieName;
		options.Cookie.HttpOnly = true;
		options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
		options.Cookie.SameSite = SameSiteMode.Lax;
		options.ExpireTimeSpan = Lifetime;
		options.SlidingExpiration = false;
	}
	#endregion
}
