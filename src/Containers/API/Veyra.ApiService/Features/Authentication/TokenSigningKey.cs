namespace Veyra.ApiService.Features.Authentication;

using System.Security.Cryptography;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads a configured ES256 key and refuses one that could not sign or validate, so that startup and use apply
///               the same checks.
/// </summary>
internal static class TokenSigningKey
{
	#region Public Methods
	/// <summary>
	/// Reads a P-256 private key.
	/// </summary>
	/// <param name="pem">The key in PEM.</param>
	/// <returns>The key, which the caller disposes.</returns>
	/// <exception cref="CryptographicException">The text is no P-256 private key.</exception>
	public static ECDsa Read(string pem)
	{
		var key = ECDsa.Create();
		try
		{
			key.ImportFromPem(pem);
			var parameters = key.ExportParameters(includePrivateParameters: true);
			CryptographicOperations.ZeroMemory(parameters.D);
			return string.Equals(parameters.Curve.Oid.Value, ECCurve.NamedCurves.nistP256.Oid.Value, StringComparison.Ordinal)
				? key
				: throw new CryptographicException("The token signing key is not on the curve P-256.");
		}
		catch (ArgumentException exception)
		{
			key.Dispose();
			throw new CryptographicException("The token signing key is no private key in PEM.", exception);
		}
		catch (CryptographicException)
		{
			key.Dispose();
			throw;
		}
	}

	/// <summary>
	/// Checks whether a text is a P-256 private key.
	/// </summary>
	/// <param name="pem">The key in PEM.</param>
	/// <returns><see langword="true"/> when the key can sign tokens.</returns>
	public static bool IsUsable(string pem)
	{
		try
		{
			using var key = Read(pem);
			return true;
		}
		catch (CryptographicException)
		{
			// The validator reports the setting by name; the reason could quote key material.
			return false;
		}
	}
	#endregion
}
