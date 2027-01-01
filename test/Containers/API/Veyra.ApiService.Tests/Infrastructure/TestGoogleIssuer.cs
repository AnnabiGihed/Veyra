namespace Veyra.ApiService.Tests.Infrastructure;

using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Signs ID tokens the way Google does, with a key of its own that the API is told to trust.
/// </summary>
internal sealed class TestGoogleIssuer : IDisposable
{
	#region Constants
	/// <summary>
	/// The client of the phone app.
	/// </summary>
	public const string Audience = "phone.apps.googleusercontent.com";

	/// <summary>
	/// The client of the admin web app.
	/// </summary>
	public const string StaffAudience = "admin.apps.googleusercontent.com";

	/// <summary>
	/// The issuer that Google signs with.
	/// </summary>
	private const string Issuer = "https://accounts.google.com";

	/// <summary>
	/// The size of the RSA key in bits.
	/// </summary>
	private const int KeySize = 2048;
	#endregion

	#region Fields
	/// <summary>
	/// The key that signs the tokens.
	/// </summary>
	private readonly RSA signingKey = RSA.Create(KeySize);
	#endregion

	#region Public Methods
	/// <summary>
	/// Creates the key source that replaces the one that calls Google.
	/// </summary>
	/// <returns>The key source.</returns>
	public IConfigurationManager<OpenIdConnectConfiguration> CreateConfigurationManager()
	{
		var configuration = new OpenIdConnectConfiguration { Issuer = Issuer };
		configuration.SigningKeys.Add(new RsaSecurityKey(signingKey.ExportParameters(includePrivateParameters: false)) { KeyId = "google-1" });
		return new StaticConfigurationManager<OpenIdConnectConfiguration>(configuration);
	}

	/// <summary>
	/// Issues an ID token that is valid for an hour.
	/// </summary>
	/// <param name="subject">The person.</param>
	/// <param name="nonce">The challenge.</param>
	/// <param name="audience">The client that asked for the token.</param>
	/// <returns>The signed token.</returns>
	public string CreateIdToken(string subject, string nonce, string audience = Audience) =>
		new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
		{
			Issuer = Issuer,
			Audience = audience,
			Expires = DateTime.UtcNow.AddHours(1),
			Claims = new Dictionary<string, object>(StringComparer.Ordinal) { ["sub"] = subject, ["nonce"] = nonce },
			SigningCredentials = new SigningCredentials(new RsaSecurityKey(signingKey) { KeyId = "google-1" }, SecurityAlgorithms.RsaSha256),
		});
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => signingKey.Dispose();
	#endregion
}
