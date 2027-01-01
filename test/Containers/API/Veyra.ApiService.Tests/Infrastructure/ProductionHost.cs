namespace Veyra.ApiService.Tests.Infrastructure;

using System.Security.Cryptography;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the API as it runs when published, with the settings that Production requires.
/// </summary>
internal static class ProductionHost
{
	#region Constants
	/// <summary>
	/// The name of the environment.
	/// </summary>
	public const string Environment = "Production";

	/// <summary>
	/// The key that the trusted proxy sends.
	/// </summary>
	public const string ProxyKey = "test-proxy-key";
	#endregion

	#region Public Methods
	/// <summary>
	/// Collects the required settings, with a new signing key.
	/// </summary>
	/// <returns>The settings, which a test may change.</returns>
	public static Dictionary<string, string?> Settings()
	{
		using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
		return new Dictionary<string, string?>(StringComparer.Ordinal)
		{
			["Tokens:Issuer"] = "https://api.veyra.test",
			["Tokens:SigningKeyPem"] = key.ExportPkcs8PrivateKeyPem(),
			["ReverseProxy:Key"] = ProxyKey,
		};
	}

	/// <summary>
	/// Creates a Production host.
	/// </summary>
	/// <param name="connectionString">The database to serve from.</param>
	/// <param name="settings">The settings, or <see langword="null"/> for the required ones.</param>
	/// <returns>The host, which the test disposes.</returns>
	public static ApiFactory Create(string connectionString, IReadOnlyDictionary<string, string?>? settings = null) =>
		new(connectionString, settings ?? Settings(), environment: Environment);
	#endregion
}
