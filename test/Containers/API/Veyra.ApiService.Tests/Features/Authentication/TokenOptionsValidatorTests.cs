namespace Veyra.ApiService.Tests.Features.Authentication;

using System.Security.Cryptography;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Veyra.ApiService.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that unusable signing keys and a local issuer stop the host at startup.
/// </summary>
public sealed class TokenOptionsValidatorTests
{
	#region Signing Key Tests
	/// <summary>
	/// Verifies that a P-256 private key is accepted in Production.
	/// </summary>
	[Fact]
	public void Validate_PrivateP256Key_Succeeds()
	{
		using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

		Assert.True(Validate(key.ExportPkcs8PrivateKeyPem(), Environments.Production));
	}

	/// <summary>
	/// Verifies that a public key is refused, because it cannot sign.
	/// </summary>
	[Fact]
	public void Validate_PublicKeyOnly_Fails()
	{
		using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

		Assert.False(Validate(key.ExportSubjectPublicKeyInfoPem(), Environments.Production));
	}

	/// <summary>
	/// Verifies that a key on another curve is refused.
	/// </summary>
	[Fact]
	public void Validate_OtherCurve_Fails()
	{
		using var key = ECDsa.Create(ECCurve.NamedCurves.nistP384);

		Assert.False(Validate(key.ExportPkcs8PrivateKeyPem(), Environments.Production));
	}

	/// <summary>
	/// Verifies that text which is no key is refused in every environment.
	/// </summary>
	[Fact]
	public void Validate_NoPem_Fails() => Assert.False(Validate("not a key", Environments.Development));

	/// <summary>
	/// Verifies that only Development may run without a key.
	/// </summary>
	/// <param name="environment">The environment.</param>
	/// <param name="expected">Whether the settings are accepted.</param>
	[Theory]
	[InlineData("Development", true)]
	[InlineData("Staging", false)]
	[InlineData("Production", false)]
	public void Validate_NoKey_DependsOnEnvironment(string environment, bool expected) =>
		Assert.Equal(expected, Validate(string.Empty, environment));
	#endregion

	#region Issuer Tests
	/// <summary>
	/// Verifies that only Production refuses an issuer that points at the machine itself.
	/// </summary>
	/// <param name="issuer">The issuer.</param>
	/// <param name="environment">The environment.</param>
	/// <param name="expected">Whether the settings are accepted.</param>
	[Theory]
	[InlineData("https://localhost:17112", "Production", false)]
	[InlineData("https://127.0.0.1", "Production", false)]
	[InlineData("https://[::1]:8080", "Production", false)]
	[InlineData("https://localhost:17112", "Development", true)]
	[InlineData("https://api.test.example", "Production", true)]
	public void Validate_Issuer_RefusesLocalhostInProduction(string issuer, string environment, bool expected)
	{
		using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

		Assert.Equal(expected, Validate(key.ExportPkcs8PrivateKeyPem(), environment, issuer));
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Validates settings with the given key.
	/// </summary>
	/// <param name="pem">The signing key.</param>
	/// <param name="environment">The environment.</param>
	/// <param name="issuer">The issuer of the tokens.</param>
	/// <returns><see langword="true"/> when the settings are accepted.</returns>
	private static bool Validate(string pem, string environment, string issuer = "https://api.test.example") =>
		new TokenOptionsValidator(new HostingEnvironment { EnvironmentName = environment })
			.Validate(name: null, new TokenOptions { Issuer = issuer, SigningKeyPem = pem })
			.Succeeded;
	#endregion
}
