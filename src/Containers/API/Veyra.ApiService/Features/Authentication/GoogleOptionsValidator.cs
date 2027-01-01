namespace Veyra.ApiService.Features.Authentication;

using Microsoft.Extensions.Options;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stops the host at startup when nobody could sign in, a client entry is blank or a client is both
///               personal and staff.
/// </summary>
/// <param name="environment">The hosting environment; only Development may run without clients.</param>
public sealed class GoogleOptionsValidator(IHostEnvironment environment) : IValidateOptions<GoogleOptions>
{
	#region Public Methods
	/// <inheritdoc />
	public ValidateOptionsResult Validate(string? name, GoogleOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);

		// Checked first: two blank entries would otherwise be reported as a shared client.
		List<string> blank = [];
		if (options.ClientIds.Any(string.IsNullOrWhiteSpace))
		{
			blank.Add("Google:ClientIds must not contain a blank entry.");
		}

		if (options.StaffClientIds.Any(string.IsNullOrWhiteSpace))
		{
			blank.Add("Google:StaffClientIds must not contain a blank entry.");
		}

		if (blank.Count > 0)
		{
			return ValidateOptionsResult.Fail(blank);
		}

		if (options.ClientIds.Intersect(options.StaffClientIds, StringComparer.Ordinal).Any())
		{
			return ValidateOptionsResult.Fail("Google:ClientIds and Google:StaffClientIds must not share a client.");
		}

		return options.ClientIds.Count == 0 && !environment.IsDevelopment()
			? ValidateOptionsResult.Fail("Google:ClientIds needs at least one client outside Development.")
			: ValidateOptionsResult.Success;
	}
	#endregion
}
