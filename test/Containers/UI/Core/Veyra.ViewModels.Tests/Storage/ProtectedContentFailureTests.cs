namespace Veyra.ViewModels.Tests.Storage;

using System.Security.Cryptography;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies which failures of the phone's key store mean that content is lost and which only that it cannot be
///               opened now.
/// </summary>
public sealed class ProtectedContentFailureTests
{
	#region Mapping Tests
	/// <summary>
	/// Verifies that altered content and an invalidated key mean the content is lost.
	/// </summary>
	/// <param name="javaClassName">The Java class of the failure.</param>
	[Theory]
	[InlineData("javax.crypto.AEADBadTagException")]
	[InlineData("android.security.keystore.KeyPermanentlyInvalidatedException")]
	public void From_ContentIsGone_IsCryptographic(string javaClassName)
	{
		var cause = new InvalidOperationException();
		var mapped = ProtectedContentFailure.From(javaClassName, cause);
		Assert.IsType<CryptographicException>(mapped);
		Assert.Same(cause, mapped.InnerException);
	}

	/// <summary>
	/// Verifies that any other failure keeps the file for a later read.
	/// </summary>
	/// <param name="javaClassName">The Java class of the failure.</param>
	[Theory]
	[InlineData("java.security.KeyStoreException")]
	[InlineData("android.os.ServiceSpecificException")]
	[InlineData("javax.crypto.IllegalBlockSizeException")]
	public void From_AnythingElse_IsAnInputOutputFailure(string javaClassName) =>
		Assert.IsType<IOException>(ProtectedContentFailure.From(javaClassName, new InvalidOperationException()));
	#endregion
}
