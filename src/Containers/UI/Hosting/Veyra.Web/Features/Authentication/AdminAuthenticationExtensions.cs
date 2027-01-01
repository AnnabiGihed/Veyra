namespace Veyra.Web.Features.Authentication;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pivot.Framework.Authentication.Google.Browser;
using Veyra.Web.Features.AccountDeletion;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers the Google sign-in of staff, the sign-in cookie and the rule that every page needs a signed-in
///               staff member.
/// </summary>
public static class AdminAuthenticationExtensions
{
	#region Constants
	/// <summary>
	/// The configuration key of the Google web client.
	/// </summary>
	public const string ClientIdKey = "Authentication:Google:ClientId";

	/// <summary>
	/// The configuration key of the secret of the Google web client.
	/// </summary>
	public const string ClientSecretKey = "Authentication:Google:ClientSecret";

	/// <summary>
	/// The name of the sign-in cookie; the prefix makes browsers require a secure cookie for this host alone.
	/// </summary>
	private const string CookieName = "__Host-veyra-admin";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers authentication and authorization. Without Google settings in Development every page stays closed and the
	/// sign-in path explains why.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <returns><see langword="true"/> when Google sign-in is configured.</returns>
	/// <exception cref="InvalidOperationException">The settings are missing outside Development.</exception>
	public static bool AddAdminAuthentication(this WebApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		var clientId = builder.Configuration[ClientIdKey];
		var clientSecret = builder.Configuration[ClientSecretKey];
		var isConfigured = !string.IsNullOrWhiteSpace(clientId) && !string.IsNullOrWhiteSpace(clientSecret);
		if (!isConfigured && !builder.Environment.IsDevelopment())
		{
			throw new InvalidOperationException($"{ClientIdKey} and {ClientSecretKey} are required outside Development.");
		}

		builder.Services.TryAddSingleton(TimeProvider.System);
		builder.Services.AddHttpContextAccessor();
		builder.Services.AddSingleton<IStaffSessionStore, StaffSessionStore>();
		builder.Services.AddSingleton<SessionClient>();
		builder.Services.AddSingleton<StaffTokenService>();
		builder.Services.AddTransient<StaffTokenHandler>();
		builder.Services.AddScoped<AuthenticationStateProvider, StaffSessionRevalidator>();
		builder.Services.AddCascadingAuthenticationState();
		var authentication = builder.Services.AddAuthentication(GoogleBrowserAuthenticationDefaults.CookieScheme);
		authentication.AddCookie(DeletionAttempt.Scheme, DeletionAttempt.ConfigureCookie);
		if (isConfigured)
		{
			authentication.AddPivotGoogleBrowser(google => Configure(google, clientId ?? string.Empty, clientSecret ?? string.Empty));
			builder.Services.AddOptions<OpenIdConnectOptions>(GoogleBrowserAuthenticationDefaults.OidcScheme)
				.Configure<IHttpContextAccessor>(ConfigureProtocol);
		}
		else
		{
			authentication.AddCookie(GoogleBrowserAuthenticationDefaults.CookieScheme, ConfigureCookie);
		}

		builder.Services.AddAuthorizationBuilder().SetFallbackPolicy(new AuthorizationPolicyBuilder()
			.RequireAuthenticatedUser()
			.RequireRole(StaffClaims.StaffRole)
			.Build());
		return isConfigured;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sets the Google client and the hooks of the host.
	/// </summary>
	/// <param name="google">The settings of Pivot.</param>
	/// <param name="clientId">The client.</param>
	/// <param name="clientSecret">The secret of the client.</param>
	private static void Configure(GoogleBrowserOptions google, string clientId, string clientSecret)
	{
		google.ClientId = clientId;
		google.ClientSecret = clientSecret;
		google.OnTicketReceived = StaffAdmission.AdmitAsync;
		google.ConfigureCookie = ConfigureCookie;
	}

	/// <summary>
	/// Makes the handler use the challenge of the API and keeps failures on this site.
	/// </summary>
	/// <param name="options">The OpenID Connect options.</param>
	/// <param name="accessor">Gives the current request.</param>
	private static void ConfigureProtocol(OpenIdConnectOptions options, IHttpContextAccessor accessor)
	{
		options.ProtocolValidator = new ApiNonceProtocolValidator(accessor, options.ProtocolValidator);
		options.Events.OnTokenValidated = StaffAdmission.CaptureIdTokenAsync;
		options.Events.OnRemoteFailure = context =>
		{
			context.Response.Redirect(DeletionAttempt.IsDeletion(context.Properties)
				? DeletionAttempt.PageWith(DeletionProblem.SignIn)
				: StaffAdmission.RefusedPath);
			context.HandleResponse();
			return Task.CompletedTask;
		};
	}

	/// <summary>
	/// Sets the sign-in cookie: eight hours at most, never extended, and refused once its session is gone.
	/// </summary>
	/// <param name="options">The cookie options.</param>
	private static void ConfigureCookie(CookieAuthenticationOptions options)
	{
		options.Cookie.Name = CookieName;
		options.Cookie.HttpOnly = true;
		options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
		options.Cookie.SameSite = SameSiteMode.Lax;
		options.ExpireTimeSpan = StaffSessionStore.Lifetime;
		options.SlidingExpiration = false;

		// Only the sign-in path may start a Google sign-in, because it needs a challenge of the API first.
		options.ForwardChallenge = null;
		options.LoginPath = SignInEndpoints.SignInPath;
		options.AccessDeniedPath = StaffAdmission.RefusedPath;
		var redirect = options.Events.OnRedirectToLogin;
		options.Events.OnRedirectToLogin = context => RedirectPageVisitsAsync(context, redirect);
		options.Events.OnValidatePrincipal = context =>
		{
			var key = context.Principal?.FindFirst(StaffClaims.SessionKey)?.Value;
			if (key is null || context.HttpContext.RequestServices.GetRequiredService<IStaffSessionStore>().Find(key) is null)
			{
				context.RejectPrincipal();
			}

			return Task.CompletedTask;
		};
	}

	/// <summary>
	/// Sends a visit of a page to the sign-in and refuses anything else. A browser says what a request is for; its icon, or
	/// the farewell of an open page after a sign-out, would follow the redirect and waste a limited sign-in challenge.
	/// </summary>
	/// <param name="context">The redirect that the cookie asks for.</param>
	/// <param name="redirect">The answer of the framework, which refuses script calls it recognises by itself.</param>
	/// <returns>A task that completes when the answer is set.</returns>
	private static Task RedirectPageVisitsAsync(
		Microsoft.AspNetCore.Authentication.RedirectContext<CookieAuthenticationOptions> context,
		Func<Microsoft.AspNetCore.Authentication.RedirectContext<CookieAuthenticationOptions>, Task> redirect)
	{
		var destination = context.Request.Headers["Sec-Fetch-Dest"].ToString();
		if (destination.Length == 0 || string.Equals(destination, "document", StringComparison.Ordinal))
		{
			return redirect(context);
		}

		context.Response.StatusCode = StatusCodes.Status401Unauthorized;
		return Task.CompletedTask;
	}
	#endregion
}
