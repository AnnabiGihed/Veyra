namespace Veyra.Web.Tests.Infrastructure;

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for Google: fixed discovery data and a token endpoint that signs an ID token with a key made for
///               the run.
/// </summary>
internal sealed class FakeGoogle : HttpMessageHandler
{
	#region Constants
	/// <summary>
	/// The OAuth client identifier the fake tokens are issued for.
	/// </summary>
	public const string ClientId = "web-client.apps.example.test";

	/// <summary>
	/// The issuer written in the fake tokens, the one Google uses.
	/// </summary>
	private const string Issuer = "https://accounts.google.com";

	/// <summary>
	/// The size of the RSA key that signs the fake tokens, in bits.
	/// </summary>
	private const int KeyBits = 2048;
	#endregion

	#region Fields
	/// <summary>
	/// The key.
	/// </summary>
	private readonly RsaSecurityKey key = new(RSA.Create(KeyBits)) { KeyId = "test-key" };
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets the nonce that the next ID token carries.
	/// </summary>
	public string Nonce { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the e-mail address that the next ID token carries.
	/// </summary>
	public string Email { get; set; } = "staff@example.test";

	/// <summary>
	/// Gets the last issued ID token.
	/// </summary>
	public string IdToken { get; private set; } = string.Empty;
	#endregion

	#region Public Methods
	/// <summary>
	/// Points the sign-in at this fake.
	/// </summary>
	/// <param name="options">The options of the sign-in.</param>
	public void Configure(OpenIdConnectOptions options)
	{
		var configuration = new OpenIdConnectConfiguration
		{
			Issuer = Issuer,
			AuthorizationEndpoint = "https://google.example.test/authorize",
			TokenEndpoint = "https://google.example.test/token",
		};
		configuration.SigningKeys.Add(key);
		options.ConfigurationManager = new StaticConfigurationManager<OpenIdConnectConfiguration>(configuration);
		options.Backchannel = new HttpClient(this, disposeHandler: false);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var now = DateTime.UtcNow;
		IdToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
		{
			Issuer = Issuer,
			Audience = ClientId,
			IssuedAt = now,
			NotBefore = now,
			Expires = now.AddMinutes(5),
			Claims = new Dictionary<string, object>(StringComparer.Ordinal)
			{
				["sub"] = "1234567890",
				["email"] = Email,
				["email_verified"] = true,
				["nonce"] = Nonce,
			},
			SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.RsaSha256),
		});
		var body = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["id_token"] = IdToken,
			["access_token"] = "google-access-token",
			["token_type"] = "Bearer",
		});
		return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
	}
	#endregion
}
