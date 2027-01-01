namespace Veyra.ViewModels.Device;

using System.Security.Cryptography;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the layout of an encrypted file: a format version, the nonce and the ciphertext with its authentication
///               tag.
/// </summary>
public static class SealedEnvelope
{
	#region Constants
	/// <summary>
	/// The only layout so far.
	/// </summary>
	private const byte Version = 1;

	/// <summary>
	/// The version byte and the nonce length byte.
	/// </summary>
	private const int HeaderLength = 2;

	/// <summary>
	/// The length of a GCM authentication tag.
	/// </summary>
	private const int TagLength = 16;
	#endregion

	#region Public Methods
	/// <summary>
	/// Joins the parts.
	/// </summary>
	/// <param name="nonce">The nonce of this encryption, at most 255 bytes.</param>
	/// <param name="encrypted">The ciphertext followed by the tag.</param>
	/// <returns>The envelope.</returns>
	/// <exception cref="System.ArgumentException">The nonce is empty or too long.</exception>
	public static byte[] Pack(byte[] nonce, byte[] encrypted)
	{
		ArgumentNullException.ThrowIfNull(nonce);
		ArgumentNullException.ThrowIfNull(encrypted);
		if (nonce.Length is 0 or > byte.MaxValue)
		{
			throw new ArgumentException("The nonce has an unusable length.", nameof(nonce));
		}

		return [Version, (byte)nonce.Length, .. nonce, .. encrypted];
	}

	/// <summary>
	/// Splits an envelope.
	/// </summary>
	/// <param name="envelope">What Pack returned.</param>
	/// <returns>The nonce and the ciphertext with its tag.</returns>
	/// <exception cref="System.Security.Cryptography.CryptographicException">The content is not an envelope of this version.</exception>
	public static (byte[] Nonce, byte[] Encrypted) Unpack(byte[] envelope)
	{
		ArgumentNullException.ThrowIfNull(envelope);
		if (envelope.Length < HeaderLength || envelope[0] != Version)
		{
			throw new CryptographicException("The content has an unknown format.");
		}

		int nonceLength = envelope[1];
		if (nonceLength == 0 || envelope.Length < HeaderLength + nonceLength + TagLength)
		{
			throw new CryptographicException("The content is incomplete.");
		}

		return (envelope[HeaderLength..(HeaderLength + nonceLength)], envelope[(HeaderLength + nonceLength)..]);
	}
	#endregion
}
