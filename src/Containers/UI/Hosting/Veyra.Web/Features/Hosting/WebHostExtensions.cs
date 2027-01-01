namespace Veyra.Web.Features.Hosting;

using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Http.Resilience;
using Pivot.Framework.Containers.API.RateLimiting;
using Pivot.Framework.Containers.AspNetCore.ReverseProxy;
using Radzen;
using System.Threading.RateLimiting;
using Veyra.ServiceDefaults;
using Veyra.Web.Components;
using Veyra.Web.Features.AccountDeletion;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Composes the back office: its services and its request pipeline. It reaches the API only and never the
///               database.
/// </summary>
public static class WebHostExtensions
{
	#region Constants
	/// <summary>
	/// The configuration key of the address of the API.
	/// </summary>
	public const string ApiAddressKey = "Api:BaseAddress";

	/// <summary>
	/// The name under which Aspire gives the address of the API.
	/// </summary>
	private const string DevelopmentApiAddress = "https+http://api";

	/// <summary>
	/// The sign-in attempts one address may start per minute.
	/// </summary>
	private const int SignInPermits = 10;

	/// <summary>
	/// The deletions one address may start per minute.
	/// </summary>
	private const int DeletionPermits = 10;

	/// <summary>
	/// The requests one address may send per minute; a page loads several files.
	/// </summary>
	private const int GeneralPermits = 600;
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers the services of the back office.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <returns><see langword="true"/> when Google sign-in is configured.</returns>
	/// <exception cref="InvalidOperationException">A required setting is missing.</exception>
	public static bool AddVeyraWeb(this WebApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		builder.AddServiceDefaults();
		builder.AddVeyraReverseProxyTrust();
		builder.AddVeyraDataProtection();
		var isConfigured = builder.AddAdminAuthentication();
		builder.Services.AddRazorComponents().AddInteractiveServerComponents();
		builder.Services.AddRadzenComponents();
		builder.Services.AddLocalization();
		builder.Services.AddMemoryCache();
		builder.Services.AddSingleton<DeletionRuns>();
		AddApiClients(builder);
		AddRateLimits(builder.Services);
		builder.Services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));
		return isConfigured;
	}

	/// <summary>
	/// Builds the request pipeline.
	/// </summary>
	/// <param name="app">The application.</param>
	/// <param name="isConfigured">Whether Google sign-in is configured.</param>
	/// <returns>The same application.</returns>
	public static WebApplication UseVeyraWeb(this WebApplication app, bool isConfigured)
	{
		ArgumentNullException.ThrowIfNull(app);
		app.UsePivotReverseProxyTrust();
		if (!app.Environment.IsDevelopment())
		{
			app.UseExceptionHandler("/error", createScopeForErrors: true);
			app.UseHsts();
		}

		app.UseVeyraSecurityHeaders();
		app.UseRouting();
		UseDeletionLanguages(app);
		app.UseAuthentication();
		app.UseRateLimiter();
		app.UseAuthorization();
		app.UseAntiforgery();
		app.MapStaticAssets().AllowAnonymous();
		app.MapVeyraHealthChecks();
		app.MapStaffSignIn(isConfigured);
		app.MapAccountDeletion(isConfigured);

		// The content security policy of the host already forbids frames; the one of Blazor would replace it.
		app.MapRazorComponents<App>().AddInteractiveServerRenderMode(options => options.ContentSecurityFrameAncestorsPolicy = null);
		return app;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Shows the deletion pages in the language of the browser. The back office keeps one language and one way to read and
	/// write numbers and dates, so no other page follows the browser.
	/// </summary>
	/// <param name="app">The application.</param>
	private static void UseDeletionLanguages(WebApplication app)
	{
		string[] languages = ["en", "fr", "nl"];
		var localization = new RequestLocalizationOptions().AddSupportedCultures(languages).AddSupportedUICultures(languages).SetDefaultCulture(languages[0]);
		localization.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
		app.UseWhen(
			context => context.Request.Path.StartsWithSegments(DeletionAttempt.PagePath, StringComparison.OrdinalIgnoreCase),
			branch => branch.UseRequestLocalization(localization));
	}

	/// <summary>
	/// Registers the HTTP clients of the API. No request that changes something is repeated, so the shared retry policy never
	/// sends a record twice or a spent refresh token again.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <exception cref="InvalidOperationException">The address of the API is missing outside Development.</exception>
	private static void AddApiClients(WebApplicationBuilder builder)
	{
		var address = builder.Configuration[ApiAddressKey];
		if (string.IsNullOrWhiteSpace(address))
		{
			address = builder.Environment.IsDevelopment()
				? DevelopmentApiAddress
				: throw new InvalidOperationException($"{ApiAddressKey} is required outside Development.");
		}

		// Relative routes are appended to the address only when its path ends with a separator.
		var parts = new UriBuilder(address);
		if (!parts.Path.EndsWith('/'))
		{
			parts.Path += '/';
		}

		var baseAddress = parts.Uri;
		builder.Services.AddHttpClient(SessionClient.ClientName, client => client.BaseAddress = baseAddress)
			.ConfigurePrimaryHttpMessageHandler(CreateDirectHandler);
		builder.Services.AddHttpClient(ApiTransport.ClientName, client => client.BaseAddress = baseAddress)
			.ConfigurePrimaryHttpMessageHandler(CreateDirectHandler)
			.AddHttpMessageHandler<StaffTokenHandler>();
		builder.Services.ConfigureAll<HttpStandardResilienceOptions>(options => options.Retry.DisableForUnsafeHttpMethods());
		builder.Services.AddScoped<ApiTransport>();
	}

	/// <summary>
	/// Creates the sender of the calls to the API. It follows no redirect and uses no proxy of the machine, which would
	/// carry the proxy key, a refresh token or an access token to another address.
	/// </summary>
	/// <returns>The handler.</returns>
	private static SocketsHttpHandler CreateDirectHandler() => new() { AllowAutoRedirect = false, UseProxy = false };

	/// <summary>
	/// Registers the limits, counted per client address.
	/// </summary>
	/// <param name="services">The service collection.</param>
	private static void AddRateLimits(IServiceCollection services)
	{
		var address = ClientIpPartitionKey.Create();
		services.AddPivotRateLimiting(options =>
		{
			options.AddPartitionedFixedWindowLimiter(SignInEndpoints.SignInPolicy, address, () => Window(SignInPermits));
			options.AddPartitionedFixedWindowLimiter(AccountDeletionEndpoints.DeletionPolicy, address, () => Window(DeletionPermits));
			options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
				RateLimitPartition.GetFixedWindowLimiter(address(context), _ => Window(GeneralPermits)));
		});
	}

	/// <summary>
	/// Describes a window of one minute without a queue.
	/// </summary>
	/// <param name="permits">The requests per window.</param>
	/// <returns>The window.</returns>
	private static FixedWindowRateLimiterOptions Window(int permits) => new() { PermitLimit = permits, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 };
	#endregion
}
