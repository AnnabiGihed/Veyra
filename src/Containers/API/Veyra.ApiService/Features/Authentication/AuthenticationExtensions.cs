namespace Veyra.ApiService.Features.Authentication;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Pivot.Framework.Application.Abstractions;
using Pivot.Framework.Authentication.Google.Mobile;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers Google sign-in, the API's own tokens and the authorization policies (ADR-0004, ADR-0016).
/// </summary>
public static class AuthenticationExtensions
{
	#region Constants
	/// <summary>
	/// The policy of every admin endpoint.
	/// </summary>
	public const string StaffPolicy = "Staff";

	/// <summary>
	/// Stands in for a client in Development without Google settings, because Pivot refuses an empty list; Google issues no
	/// token for it.
	/// </summary>
	private const string UnconfiguredClient = "google-client-not-configured";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers authentication and authorization. Every endpoint needs a signed-in account unless it allows anonymous access.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <param name="configuration">The host configuration.</param>
	/// <returns>The same service collection.</returns>
	public static IServiceCollection AddVeyraAuthentication(this IServiceCollection services, IConfiguration configuration)
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(configuration);
		services.AddOptions<TokenOptions>().Bind(configuration.GetSection(TokenOptions.SectionName)).ValidateOnStart();
		services.AddOptions<GoogleOptions>().Bind(configuration.GetSection(GoogleOptions.SectionName)).ValidateOnStart();
		services.AddSingleton<IValidateOptions<TokenOptions>, TokenOptionsValidator>();
		services.AddSingleton<IValidateOptions<GoogleOptions>, GoogleOptionsValidator>();
		services.AddSingleton<SigningKeyRing>();
		services.AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>();
		services.AddSingleton<IStaffDirectory, StaffDirectory>();
		services.AddHttpContextAccessor();
		services.AddScoped<RequestAccount>();
		services.AddScoped<IAccountContext>(provider => provider.GetRequiredService<RequestAccount>());
		services.AddScoped<ICurrentUserProvider>(provider => provider.GetRequiredService<RequestAccount>());
		AddGoogle(services, configuration);
		services.AddSingleton<IConfigureOptions<JwtBearerOptions>, JwtBearerSetup>();
		services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
		services.AddScoped<IAuthorizationHandler, StaffRequirementHandler>();
		services.AddAuthorizationBuilder()
			.SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
			.AddPolicy(StaffPolicy, policy => policy
				.RequireAuthenticatedUser()
				.RequireRole(AccessTokenIssuer.StaffRole)
				.AddRequirements(new StaffRequirement()));
		return services;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Registers Pivot's Google exchange for the clients of the phone and the admin web app.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <param name="configuration">The host configuration.</param>
	private static void AddGoogle(IServiceCollection services, IConfiguration configuration)
	{
		var google = configuration.GetSection(GoogleOptions.SectionName).Get<GoogleOptions>() ?? new GoogleOptions();
		string[] clients = [.. google.ClientIds, .. google.StaffClientIds];
		services.AddHttpClient();
		services.AddSingleton<IConfigurationManager<OpenIdConnectConfiguration>>(provider => new ConfigurationManager<OpenIdConnectConfiguration>(
			google.MetadataAddress.AbsoluteUri,
			new OpenIdConnectConfigurationRetriever(),
			provider.GetRequiredService<IHttpClientFactory>().CreateClient()));
		services.AddPivotGoogleMobileSignIn(options =>
		{
			options.ServerClientIds = clients.Length == 0 ? [UnconfiguredClient] : clients;
			options.SigningKeySource = provider => provider.GetRequiredService<IConfigurationManager<OpenIdConnectConfiguration>>();
		});
		services.AddScoped<GoogleChallengeStore>();
		services.AddScoped<IGoogleSignInChallengeStore>(provider => provider.GetRequiredService<GoogleChallengeStore>());
		services.AddScoped<IGoogleSignInVerifier, GoogleSignInVerifier>();
	}
	#endregion
}
