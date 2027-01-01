namespace Veyra.Web.Tests.Infrastructure;

using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Pivot.Framework.Authentication.Google.Browser;
using Veyra.Web.Components;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the real web host with a fake API and, when asked, a fake Google.
/// </summary>
/// <param name="environment">The environment of the host.</param>
/// <param name="settings">The settings of the host.</param>
internal sealed class WebFactory(string environment, IReadOnlyDictionary<string, string> settings) : WebApplicationFactory<App>
{
	#region Constants
	/// <summary>
	/// The key with which the test proxy proves itself to the web host.
	/// </summary>
	public const string ProxyKey = "test-proxy-key-0123456789-0123456789-abcdef";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the fake API.
	/// </summary>
	public FakeApi Api { get; } = new();

	/// <summary>
	/// Gets or sets a handler that receives the API calls instead of <see cref="Api"/>.
	/// </summary>
	public HttpMessageHandler? ApiHandler { get; set; }

	/// <summary>
	/// Gets the fake Google.
	/// </summary>
	public FakeGoogle Google { get; } = new();
	#endregion

	#region Factory Methods
	/// <summary>
	/// Builds the settings that a published host needs, with made-up values.
	/// </summary>
	/// <returns>The settings.</returns>
	public static Dictionary<string, string> Settings() => new(StringComparer.Ordinal)
	{
		["Api:BaseAddress"] = "https://api.veyra.test",
		["Authentication:Google:ClientId"] = FakeGoogle.ClientId,
		["Authentication:Google:ClientSecret"] = "made-up-secret",
		["DataProtection:KeysPath"] = TestKeys.NewFolder(),
		["ReverseProxy:Key"] = ProxyKey,
	};

	/// <summary>
	/// Starts a published host.
	/// </summary>
	/// <returns>The factory.</returns>
	public static WebFactory Production() => new(Environments.Production, Settings());
	#endregion

	#region Public Methods
	/// <summary>
	/// Creates a browser that keeps cookies and follows no redirect.
	/// </summary>
	/// <returns>The client.</returns>
	public HttpClient CreateBrowser() => CreateClient(new WebApplicationFactoryClientOptions
	{
		BaseAddress = new Uri("https://admin.veyra.test"),
		AllowAutoRedirect = false,
	});
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.UseEnvironment(environment);

		// A published host has the framework scripts on disk; a test host finds them through this manifest.
		builder.UseStaticWebAssets();
		foreach (var (key, value) in settings)
		{
			builder.UseSetting(key, value);
		}

		builder.ConfigureTestServices(services =>
		{
			services.AddHttpClient(SessionClient.ClientName).ConfigurePrimaryHttpMessageHandler(() => ApiHandler ?? Api);
			services.AddHttpClient(ApiTransport.ClientName).ConfigurePrimaryHttpMessageHandler(() => ApiHandler ?? Api);
			services.PostConfigure<OpenIdConnectOptions>(GoogleBrowserAuthenticationDefaults.OidcScheme, Google.Configure);
		});
	}
	#endregion
}
