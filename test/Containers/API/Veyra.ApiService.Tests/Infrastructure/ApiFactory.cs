namespace Veyra.ApiService.Tests.Infrastructure;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Veyra.ApiService.Features.Authentication;
using Veyra.Application.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the real API in memory. Only the keys of Google are replaced, by those of a test issuer.
/// </summary>
/// <param name="connectionString">The database to serve from.</param>
/// <param name="settings">Settings that replace those of the tests.</param>
/// <param name="clock">A clock that replaces the one of the system, for tests that depend on the time of day.</param>
/// <param name="environment">The environment the API runs in.</param>
/// <param name="meals">Meal needs that replace those of the meal plans, for tests that need exact amounts per day.</param>
internal sealed class ApiFactory(string connectionString, IReadOnlyDictionary<string, string?>? settings = null, TimeProvider? clock = null, string environment = "Development", IMealDemandReader? meals = null)
	: WebApplicationFactory<TokenOptions>
{
	#region Constants
	/// <summary>
	/// The Google subject that is on the staff allow list.
	/// </summary>
	public const string StaffSubject = "staff-1";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the stand-in for Google.
	/// </summary>
	public TestGoogleIssuer Google { get; } = new();
	#endregion

	#region Public Methods
	/// <summary>
	/// Creates a client that has not signed in.
	/// </summary>
	/// <returns>The client.</returns>
	public ApiClient CreateAnonymousClient() => new(CreateClient(), Google);

	/// <summary>
	/// Creates a client that is signed in as a new person.
	/// </summary>
	/// <returns>The client.</returns>
	public async Task<ApiClient> CreateSignedInClientAsync()
	{
		var client = CreateAnonymousClient();
		await client.SignInAsync($"person-{Guid.NewGuid():N}").ConfigureAwait(false);
		return client;
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		builder.UseEnvironment(environment);
		builder.UseSetting("ConnectionStrings:Veyra", connectionString);

		// The test database is migrated once by the server fixture.
		builder.UseSetting("Database:MigrateOnStart", "false");
		builder.UseSetting("Google:ClientIds:0", TestGoogleIssuer.Audience);
		builder.UseSetting("Google:StaffClientIds:0", TestGoogleIssuer.StaffAudience);
		builder.UseSetting("Google:StaffSubjects:0", StaffSubject);

		// Every test calls from the same address, so the limit per address must not count between tests.
		builder.UseSetting("RateLimits:SignInPermits", "10000");
		builder.UseSetting("RateLimits:GeneralPermits", "100000");
		foreach (var (key, value) in settings ?? new Dictionary<string, string?>(StringComparer.Ordinal))
		{
			builder.UseSetting(key, value);
		}

		builder.ConfigureTestServices(services =>
		{
			services.RemoveAll<IConfigurationManager<OpenIdConnectConfiguration>>();
			services.AddSingleton(Google.CreateConfigurationManager());
			if (clock is not null)
			{
				services.RemoveAll<TimeProvider>();
				services.AddSingleton(clock);
			}

			if (meals is not null)
			{
				services.RemoveAll<IMealDemandReader>();
				services.AddSingleton(meals);
			}
		});
	}

	/// <inheritdoc />
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			Google.Dispose();
		}

		base.Dispose(disposing);
	}
	#endregion
}
