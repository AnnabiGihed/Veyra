namespace Veyra.ApiService.Features.Health;

using Microsoft.Extensions.Options;
using Veyra.Application.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Refuses unreviewed health numbers outside Development.
/// </summary>
/// <param name="environment">The host environment.</param>
public sealed class HealthPolicyOptionsValidator(IHostEnvironment environment) : IValidateOptions<HealthPolicyOptions>
{
	#region Public Methods
	/// <inheritdoc />
	public ValidateOptionsResult Validate(string? name, HealthPolicyOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		return options.AllowUnreviewed && !environment.IsDevelopment()
			? ValidateOptionsResult.Fail("HealthPolicy:AllowUnreviewed is allowed in Development only.")
			: ValidateOptionsResult.Success;
	}
	#endregion
}
