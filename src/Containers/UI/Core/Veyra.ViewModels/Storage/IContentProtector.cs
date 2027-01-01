namespace Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Encrypts what the app stores; the phone implements it with AES-GCM and a key that never leaves the Android
///               KeyStore.
/// </summary>
public interface IContentProtector
{
	#region Methods
	/// <summary>
	/// Encrypts with authentication, using a fresh nonce for every call.
	/// </summary>
	/// <param name="content">The clear content.</param>
	/// <returns>The sealed content including nonce and authentication tag.</returns>
	byte[] Protect(byte[] content);

	/// <summary>
	/// Decrypts and verifies.
	/// </summary>
	/// <param name="sealedContent">What <see cref="Protect"/> returned.</param>
	/// <returns>The clear content.</returns>
	/// <exception cref="System.Security.Cryptography.CryptographicException">The content was altered or the key is gone.</exception>
	byte[] Unprotect(byte[] sealedContent);

	/// <summary>
	/// Drops the key, so that a new one is made at the next use. Nothing sealed before can be opened afterwards. A
	/// protector without a stored key does nothing.
	/// </summary>
	/// <exception cref="IOException">The key could not be removed now.</exception>
	void Reset()
	{
	}
	#endregion
}
