namespace Veyra.ApiService.Tests.Features.Authentication;

using Microsoft.Extensions.Hosting.Internal;
using Veyra.ApiService.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that blank Google clients, as an unfilled secret file gives, stop the host.
/// </summary>
public sealed class GoogleOptionsValidatorTests
{
	#region Blank Entry Tests
	/// <summary>
	/// Verifies that a blank entry is refused and the message names the setting.
	/// </summary>
	/// <param name="phone">The client of the phone app.</param>
	/// <param name="staff">The client of the admin web app.</param>
	/// <param name="setting">The setting that the message names.</param>
	[Theory]
	[InlineData("", "web", "Google:ClientIds")]
	[InlineData("phone", " ", "Google:StaffClientIds")]
	public void Validate_BlankEntry_NamesTheSetting(string phone, string staff, string setting)
	{
		var result = Validate(phone, staff);

		Assert.True(result.Failed);
		Assert.Equal($"{setting} must not contain a blank entry.", Assert.Single(result.Failures ?? []));
	}

	/// <summary>
	/// Verifies that two blank lists are reported as blank, not as a shared client.
	/// </summary>
	[Fact]
	public void Validate_BothBlank_ReportsBoth() => Assert.Equal(2, Validate(string.Empty, string.Empty).Failures?.Count());
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Validates one client of each kind in Production.
	/// </summary>
	/// <param name="phone">The client of the phone app.</param>
	/// <param name="staff">The client of the admin web app.</param>
	/// <returns>The outcome.</returns>
	private static Microsoft.Extensions.Options.ValidateOptionsResult Validate(string phone, string staff) =>
		new GoogleOptionsValidator(new HostingEnvironment { EnvironmentName = "Production" })
			.Validate(name: null, new GoogleOptions { ClientIds = [phone], StaffClientIds = [staff] });
	#endregion
}
