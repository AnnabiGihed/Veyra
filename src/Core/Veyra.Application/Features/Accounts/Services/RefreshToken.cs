namespace Veyra.Application.Features.Accounts.Services;

using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Creates refresh tokens and hashes them. The clear token exists only in the answer to the device.
/// </summary>
public static class RefreshToken
{
	#region Constants
	/// <summary>
	/// The random bytes of a token: 256 bits.
	/// </summary>
	private const int ByteCount = 32;
	#endregion

	#region Public Methods
	/// <summary>
	/// Creates a random token.
	/// </summary>
	/// <returns>The token in base64url.</returns>
	public static string Create() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(ByteCount));

	/// <summary>
	/// Hashes a token the way the server stores it.
	/// </summary>
	/// <param name="token">The clear token.</param>
	/// <returns>SHA-256 in lowercase hexadecimal.</returns>
	public static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
	#endregion
}
