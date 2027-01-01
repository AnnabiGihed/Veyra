namespace Veyra.ApiService.Features.Authentication;

using Microsoft.Extensions.Options;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stops the host at startup when the token settings cannot work.
/// </summary>
/// <param name="environment">The hosting environment; only Development may run without a signing key.</param>
public sealed class TokenOptionsValidator(IHostEnvironment environment) : IValidateOptions<TokenOptions>
{
	#region Public Methods
	/// <inheritdoc />
	public ValidateOptionsResult Validate(string? name, TokenOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		List<string> failures = [];
		if (string.IsNullOrWhiteSpace(options.Issuer))
		{
			failures.Add("Tokens:Issuer is required.");
		}
		else if (environment.IsProduction() && IsLocalAddress(options.Issuer))
		{
			// The issuer of the development settings would otherwise end up in published tokens.
			failures.Add("Tokens:Issuer must not be a localhost address in Production.");
		}

		if (string.IsNullOrWhiteSpace(options.SigningKeyPem))
		{
			if (!environment.IsDevelopment())
			{
				failures.Add("Tokens:SigningKeyPem is required outside Development.");
			}
		}
		else if (!TokenSigningKey.IsUsable(options.SigningKeyPem))
		{
			failures.Add("Tokens:SigningKeyPem is not a P-256 private key in PEM.");
		}

		if (!string.IsNullOrWhiteSpace(options.PreviousSigningKeyPem) && !TokenSigningKey.IsUsable(options.PreviousSigningKeyPem))
		{
			failures.Add("Tokens:PreviousSigningKeyPem is not a P-256 private key in PEM.");
		}

		return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether an issuer points at the machine itself.
	/// </summary>
	/// <param name="issuer">The configured issuer.</param>
	/// <returns><see langword="true"/> for a localhost or loopback address.</returns>
	private static bool IsLocalAddress(string issuer) => Uri.TryCreate(issuer, UriKind.Absolute, out var address) && address.IsLoopback;
	#endregion
}
