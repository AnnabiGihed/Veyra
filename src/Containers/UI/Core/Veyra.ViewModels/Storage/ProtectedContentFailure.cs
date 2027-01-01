namespace Veyra.ViewModels.Storage;

using System.Security.Cryptography;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Decides what a failure of the phone's key store means for stored content, because a wrong answer deletes a
///               file that could still have been read.
/// </summary>
public static class ProtectedContentFailure
{
	#region Public Methods
	/// <summary>
	/// Turns a failure while opening content into the exception the callers understand.
	/// </summary>
	/// <param name="javaClassName">The full Java class name of the failure.</param>
	/// <param name="cause">The failure.</param>
	/// <returns>A <see cref="CryptographicException"/> when the content is lost, so that the caller discards it; otherwise
	/// an <see cref="IOException"/>, so that the file is kept and read again later.</returns>
	public static Exception From(string javaClassName, Exception cause) => javaClassName switch
	{
		"javax.crypto.AEADBadTagException" => new CryptographicException("The content was altered.", cause),
		"android.security.keystore.KeyPermanentlyInvalidatedException" => new CryptographicException("The key was invalidated.", cause),
		_ => new IOException("The content cannot be opened now.", cause),
	};
	#endregion
}
