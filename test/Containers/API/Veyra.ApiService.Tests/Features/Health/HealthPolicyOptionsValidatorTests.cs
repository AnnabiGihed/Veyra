namespace Veyra.ApiService.Tests.Features.Health;

using Microsoft.Extensions.Hosting.Internal;
using Veyra.ApiService.Features.Health;
using Veyra.Application.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies where unreviewed health numbers may be allowed.
/// </summary>
public sealed class HealthPolicyOptionsValidatorTests
{
	#region Validation Tests
	/// <summary>
	/// Verifies that only Development accepts the allowance.
	/// </summary>
	/// <param name="environment">The environment name.</param>
	/// <param name="isValid">Whether the options are accepted.</param>
	[Theory]
	[InlineData("Development", true)]
	[InlineData("Production", false)]
	public void Validate_AllowUnreviewed_OnlyInDevelopment(string environment, bool isValid)
	{
		var validator = new HealthPolicyOptionsValidator(new HostingEnvironment { EnvironmentName = environment });

		var result = validator.Validate(null, new HealthPolicyOptions { AllowUnreviewed = true });

		Assert.Equal(isValid, result.Succeeded);
	}
	#endregion
}
