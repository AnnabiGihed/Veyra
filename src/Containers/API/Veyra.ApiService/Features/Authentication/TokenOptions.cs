namespace Veyra.ApiService.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures the access tokens of the API.
/// </summary>
public sealed class TokenOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "Tokens";

	/// <summary>
	/// The audience of every access token.
	/// </summary>
	public const string Audience = "veyra-api";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the issuer that tokens carry and requests are checked against.
	/// </summary>
	public string Issuer { get; init; } = string.Empty;

	/// <summary>
	/// Gets the P-256 private key in PEM that signs tokens. It is a secret. Development may leave it empty and then uses a key
	/// that lives as long as the process.
	/// </summary>
	public string SigningKeyPem { get; init; } = string.Empty;

	/// <summary>
	/// Gets the previous signing key in PEM, accepted while tokens signed with it are still valid. It is a secret.
	/// </summary>
	public string PreviousSigningKeyPem { get; init; } = string.Empty;
	#endregion
}
