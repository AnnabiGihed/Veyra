namespace Veyra.ApiService.Features.Authentication;

using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the ES256 key that signs access tokens and the keys that validate them. The key identifier is the
///               thumbprint of the key, so a rotation needs no list of names.
/// </summary>
public sealed class SigningKeyRing : IDisposable
{
	#region Fields
	/// <summary>
	/// The keys to dispose.
	/// </summary>
	private readonly List<ECDsa> keys = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the key that signs new tokens.
	/// </summary>
	public ECDsaSecurityKey Current { get; }

	/// <summary>
	/// Gets the keys that validate tokens, the current one first.
	/// </summary>
	public IReadOnlyList<SecurityKey> ValidationKeys { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SigningKeyRing"/> class.
	/// </summary>
	/// <param name="options">The token settings.</param>
	/// <exception cref="CryptographicException">A configured key is not a P-256 key in PEM.</exception>
	public SigningKeyRing(IOptions<TokenOptions> options)
	{
		ArgumentNullException.ThrowIfNull(options);
		var settings = options.Value;
		Current = Load(settings.SigningKeyPem);
		ValidationKeys = string.IsNullOrWhiteSpace(settings.PreviousSigningKeyPem) ? [Current] : [Current, Load(settings.PreviousSigningKeyPem)];
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => keys.ForEach(key => key.Dispose());
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a key, or creates one for the life of the process when none is configured; the validator allows that in
	/// Development only.
	/// </summary>
	/// <param name="pem">The key in PEM, or an empty text.</param>
	/// <returns>The key with its thumbprint as identifier.</returns>
	private ECDsaSecurityKey Load(string pem)
	{
		var key = string.IsNullOrWhiteSpace(pem) ? ECDsa.Create(ECCurve.NamedCurves.nistP256) : TokenSigningKey.Read(pem);
		keys.Add(key);
		var securityKey = new ECDsaSecurityKey(key);
		securityKey.KeyId = Base64UrlEncoder.Encode(JsonWebKeyConverter.ConvertFromECDsaSecurityKey(securityKey).ComputeJwkThumbprint());
		return securityKey;
	}
	#endregion
}
