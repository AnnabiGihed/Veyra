namespace Veyra.Web.Tests.Features.Public;

using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what every public page asks of the browser and the eye: no refused request for its icon, and
///               buttons whose text can be read.
/// </summary>
public sealed partial class PublicPageTests
{
	#region Constants
	/// <summary>
	/// The lowest contrast of normal text against its background (WCAG 2.2, success criterion 1.4.3).
	/// </summary>
	private const double MinimumContrast = 4.5;
	#endregion

	#region Icon Tests
	/// <summary>
	/// A public page names its icon, and the icon is served without a sign-in: otherwise the browser asks for one by
	/// itself and is refused.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Page_Public_NamesAnIconThatNeedsNoSignIn()
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(new Uri("/account-deletion", UriKind.Relative));
		using var icon = await browser.GetAsync(new Uri("/favicon.svg", UriKind.Relative));

		Assert.Contains("<link rel=\"icon\" type=\"image/svg+xml\" href=\"favicon.svg\"", page, StringComparison.Ordinal);
		Assert.Equal(HttpStatusCode.OK, icon.StatusCode);
	}
	#endregion

	#region Contrast Tests
	/// <summary>
	/// The text of every button of the public pages stands out enough, at rest and under the pointer.
	/// </summary>
	/// <param name="text">The theme variable of the text.</param>
	/// <param name="selector">The rule of public.css that sets the background.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("--rz-on-primary", ".public-main .public-button {")]
	[InlineData("--rz-on-primary", ".public-main .public-button:focus-visible {")]
	[InlineData("--rz-on-danger", ".public-main button.public-danger {")]
	[InlineData("--rz-on-danger", ".public-main button.public-danger:focus-visible {")]
	[InlineData("--rz-text-color", ".public-main button.public-secondary {")]
	[InlineData("--rz-text-color", ".public-main button.public-secondary:focus-visible {")]
	public async Task Button_OfAPublicPage_HasReadableText(string text, string selector)
	{
		using var host = WebFactory.Production();
		using var browser = host.CreateBrowser();
		var style = await browser.GetStringAsync(new Uri("/css/public.css", UriKind.Relative));
		var theme = await browser.GetStringAsync(new Uri("/_content/Radzen.Blazor/css/material-base.css", UriKind.Relative));

		var rule = style[style.IndexOf(selector, StringComparison.Ordinal)..];
		var background = BackgroundVariable().Match(rule).Groups["name"].Value;

		var contrast = Contrast(Luminance(theme, text), Luminance(theme, background));
		Assert.True(contrast >= MinimumContrast, string.Create(CultureInfo.InvariantCulture, $"{text} on {background} has a contrast of {contrast:F2}."));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the background of the first rule in a text.
	/// </summary>
	/// <returns>The pattern.</returns>
	[GeneratedRegex("background-color: var\\((?<name>--[a-z0-9-]+)\\)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
	private static partial Regex BackgroundVariable();

	/// <summary>
	/// Computes the relative luminance of a theme colour, following the variables it refers to.
	/// </summary>
	/// <param name="theme">The theme.</param>
	/// <param name="variable">The name of the colour.</param>
	/// <returns>The luminance, from 0 for black to 1 for white.</returns>
	private static double Luminance(string theme, string variable)
	{
		var value = Regex.Match(theme, $"{variable}:\\s*(?<value>[^;}}]+)", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1)).Groups["value"].Value.Trim();
		if (value.StartsWith("var(", StringComparison.Ordinal))
		{
			return Luminance(theme, value[4..^1]);
		}

		var colour = int.Parse(value.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
		return (0.2126 * Linear(colour >> 16)) + (0.7152 * Linear(colour >> 8)) + (0.0722 * Linear(colour));
	}

	/// <summary>
	/// Removes the gamma of one colour channel.
	/// </summary>
	/// <param name="shifted">The colour with the channel in its lowest byte.</param>
	/// <returns>The linear value.</returns>
	private static double Linear(int shifted)
	{
		var channel = (shifted & 0xFF) / 255d;
		return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
	}

	/// <summary>
	/// Computes the contrast ratio of two luminances.
	/// </summary>
	/// <param name="first">One luminance.</param>
	/// <param name="second">The other luminance.</param>
	/// <returns>The ratio, from 1 to 21.</returns>
	private static double Contrast(double first, double second) => (Math.Max(first, second) + 0.05) / (Math.Min(first, second) + 0.05);
	#endregion
}
