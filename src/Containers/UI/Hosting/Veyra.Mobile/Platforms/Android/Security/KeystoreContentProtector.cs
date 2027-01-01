namespace Veyra.Mobile.Security;

using System.Security.Cryptography;
using Android.Security.Keystore;
using Java.Security;
using Javax.Crypto;
using Javax.Crypto.Spec;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Encrypts the app's files with AES-GCM and a key that is generated in the Android KeyStore and never leaves
///               it.
/// </summary>
public sealed class KeystoreContentProtector : IContentProtector
{
	#region Constants
	/// <summary>
	/// The system store that holds the key.
	/// </summary>
	private const string Store = "AndroidKeyStore";

	/// <summary>
	/// The name of the key.
	/// </summary>
	private const string Alias = "veyra.files";

	/// <summary>
	/// Authenticated encryption; the platform chooses a fresh nonce for every encryption.
	/// </summary>
	private const string Transformation = "AES/GCM/NoPadding";

	/// <summary>
	/// The key length.
	/// </summary>
	private const int KeyBits = 256;

	/// <summary>
	/// The authentication tag length.
	/// </summary>
	private const int TagBits = 128;
	#endregion

	#region Fields
	/// <summary>
	/// Keeps two first uses from generating two keys.
	/// </summary>
	private readonly Lock keyGate = new();
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public byte[] Protect(byte[] content)
	{
		ArgumentNullException.ThrowIfNull(content);
		try
		{
			try
			{
				return Encrypt(content);
			}
			catch (KeyPermanentlyInvalidatedException)
			{
				// What the old key protected is lost either way; without a new key nothing could be stored again.
				DeleteKey();
				return Encrypt(content);
			}
		}
		catch (Java.Lang.Exception exception)
		{
			throw new IOException("The content cannot be protected now.", exception);
		}
	}

	/// <inheritdoc />
	public byte[] Unprotect(byte[] sealedContent)
	{
		ArgumentNullException.ThrowIfNull(sealedContent);
		var (nonce, encrypted) = SealedEnvelope.Unpack(sealedContent);
		try
		{
			using var cipher = CreateCipher();
			using var parameters = new GCMParameterSpec(TagBits, nonce);
			cipher.Init(Javax.Crypto.CipherMode.DecryptMode, Key(createMissing: false), parameters);
			return cipher.DoFinal(encrypted) ?? throw new IOException("The content cannot be opened now.");
		}
		catch (Java.Lang.Exception exception)
		{
			throw ProtectedContentFailure.From(exception.Class?.Name ?? string.Empty, exception);
		}
	}

	/// <inheritdoc />
	public void Reset()
	{
		try
		{
			DeleteKey();
		}
		catch (Java.Lang.Exception exception)
		{
			throw new IOException("The key cannot be removed now.", exception);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates the cipher.
	/// </summary>
	/// <returns>A cipher for <see cref="Transformation"/> that is not yet initialised.</returns>
	/// <exception cref="IOException">The phone offers no such cipher.</exception>
	private static Cipher CreateCipher() =>
		Cipher.GetInstance(Transformation) ?? throw new IOException("This phone has no AES-GCM.");

	/// <summary>
	/// Generates the key inside the KeyStore.
	/// </summary>
	/// <returns>A new AES key of <see cref="KeyBits"/> bits under <see cref="Alias"/> that never leaves the KeyStore.</returns>
	/// <exception cref="IOException">The phone gives no key generator or no key.</exception>
	private static IKey Generate()
	{
		using var generator = KeyGenerator.GetInstance(KeyProperties.KeyAlgorithmAes, Store)
			?? throw new IOException("This phone has no key generator.");
		using var builder = new KeyGenParameterSpec.Builder(Alias, KeyStorePurpose.Encrypt | KeyStorePurpose.Decrypt);
		using var specification = builder
			.SetBlockModes(KeyProperties.BlockModeGcm)
			.SetEncryptionPaddings(KeyProperties.EncryptionPaddingNone)
			.SetKeySize(KeyBits)
			.Build();
		generator.Init(specification);
		return generator.GenerateKey() ?? throw new IOException("The key could not be generated.");
	}

	/// <summary>
	/// Reads the key.
	/// </summary>
	/// <param name="createMissing">Whether a missing key is generated; never when decrypting.</param>
	/// <returns>A handle of the key under <see cref="Alias"/>.</returns>
	/// <exception cref="CryptographicException">The key is gone and <paramref name="createMissing"/> is false.</exception>
	/// <exception cref="IOException">The KeyStore or the key cannot be loaded now.</exception>
	private IKey Key(bool createMissing)
	{
		lock (keyGate)
		{
			using var store = KeyStore.GetInstance(Store) ?? throw new IOException("This phone has no KeyStore.");
			store.Load(null);
			if (!store.ContainsAlias(Alias))
			{
				return createMissing ? Generate() : throw new CryptographicException("The key is gone.");
			}

			return store.GetKey(Alias, null) ?? throw new IOException("The key cannot be loaded now.");
		}
	}

	/// <summary>
	/// Encrypts with the key, creating it when there is none.
	/// </summary>
	/// <param name="content">The content.</param>
	/// <returns>The sealed content.</returns>
	private byte[] Encrypt(byte[] content)
	{
		using var cipher = CreateCipher();
		cipher.Init(Javax.Crypto.CipherMode.EncryptMode, Key(createMissing: true));
		var encrypted = cipher.DoFinal(content) ?? throw new IOException("The content cannot be protected now.");
		var nonce = cipher.GetIV() ?? throw new IOException("The content cannot be protected now.");
		return SealedEnvelope.Pack(nonce, encrypted);
	}

	/// <summary>
	/// Removes an invalidated key.
	/// </summary>
	private void DeleteKey()
	{
		lock (keyGate)
		{
			using var store = KeyStore.GetInstance(Store) ?? throw new IOException("This phone has no KeyStore.");
			store.Load(null);
			store.DeleteEntry(Alias);
		}
	}
	#endregion
}
