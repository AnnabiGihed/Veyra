namespace Veyra.Web.Tests.Features.Shared;

using System.Globalization;
using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Retail;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that typed numbers and dates mean what a Belgian person means, whatever the culture of the process.
/// </summary>
public sealed class NumberInputTests : PageTest
{
	#region Constants
	/// <summary>
	/// The route of the ingredients.
	/// </summary>
	private const string Ingredients = "api/v1/admin/catalog/ingredients";
	#endregion

	#region Number Tests
	/// <summary>
	/// A comma and a dot are both the decimal sign.
	/// </summary>
	/// <param name="culture">The culture of the process.</param>
	/// <param name="typed">The typed energy.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("en-US", "2,50")]
	[InlineData("en-US", "2.50")]
	[InlineData("nl-BE", "2,50")]
	[InlineData("nl-BE", "2.50")]
	public async Task Number_WithEitherDecimalSign_IsReadAsTypedByABelgian(string culture, string typed)
	{
		CultureInfo.CurrentCulture = new CultureInfo(culture);
		var cut = await OpenCarrotAsync();
		await cut.Find("#Kcal").ChangeAsync(new() { Value = typed });

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)
			&& (call.Body.Contains("\"kcal\":2.5,", StringComparison.Ordinal) || call.Body.Contains("\"kcal\":2.50,", StringComparison.Ordinal))));
	}

	/// <summary>
	/// A group separator, both signs or words keep the form open and send nothing.
	/// </summary>
	/// <param name="typed">The typed energy.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("1.000,5")]
	[InlineData("1,000.5")]
	[InlineData("1 000")]
	[InlineData("1.000")]
	[InlineData("1,2,3")]
	[InlineData("1e3")]
	[InlineData("twelve")]
	public async Task Number_ThatIsAmbiguousOrNoNumber_IsRefused(string typed)
	{
		var cut = await OpenCarrotAsync();
		await cut.Find("#Kcal").ChangeAsync(new() { Value = typed });

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Energy (kcal): write a number", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		Assert.Equal(typed, cut.Find("#Kcal").GetAttribute("value"));
	}

	/// <summary>
	/// Stored numbers show with a comma, also under a culture that writes a dot.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Number_Stored_ShowsInBelgianNotation()
	{
		CultureInfo.CurrentCulture = new CultureInfo("en-US");

		var cut = await OpenCarrotAsync();

		Assert.Equal("0,5", cut.Find("#Salt").GetAttribute("value"));
	}

	/// <summary>
	/// A latitude is read with a comma, and one outside the earth is refused.
	/// </summary>
	/// <param name="typed">The typed latitude.</param>
	/// <param name="isAccepted">Whether it is sent.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("51,05", true)]
	[InlineData("91", false)]
	public async Task Latitude_Typed_IsReadAndBounded(string typed, bool isAccepted)
	{
		CultureInfo.CurrentCulture = new CultureInfo("en-US");
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		Api.Answer($"PUT api/v1/admin/retail/stores/{Samples.Id}", Samples.Store());
		var cut = Render<Stores>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Colruyt Gent", StringComparison.Ordinal));
		await Button(cut, "Edit Colruyt Gent").ClickAsync(new());
		await cut.Find("#Latitude").ChangeAsync(new() { Value = typed });

		await cut.Find("form:not([role=search])").SubmitAsync();

		if (isAccepted)
		{
			await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => call.Body.Contains("\"latitude\":51.05,", StringComparison.Ordinal)));
		}
		else
		{
			await cut.WaitForAssertionAsync(() => Assert.Contains("between -90 and 90", cut.Markup, StringComparison.Ordinal));
			Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		}
	}
	#endregion

	#region Price Tests
	/// <summary>
	/// A price and its day are read day first with a comma, and the list shows the price with a comma.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Price_AndDay_AreReadTheBelgianWay()
	{
		CultureInfo.CurrentCulture = new CultureInfo("en-US");
		var cut = await ReplaceAsync();
		await cut.Find("#PriceEur").ChangeAsync(new() { Value = "3,20" });
		await cut.Find("#ObservedAtUtc").ChangeAsync(new() { Value = "02/03/2026 10:15" });

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => call.Body.Contains("\"observedAtUtc\":\"2026-03-02T10:15:00", StringComparison.Ordinal)
			&& (call.Body.Contains("\"priceEur\":3.2,", StringComparison.Ordinal) || call.Body.Contains("\"priceEur\":3.20,", StringComparison.Ordinal))));
		await cut.WaitForAssertionAsync(() => Assert.Contains("2,49 EUR", cut.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// A day that only an American reading allows is refused, also where the field may stay empty.
	/// </summary>
	/// <param name="field">The field.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("#ObservedAtUtc")]
	[InlineData("#ConfirmedAtUtc")]
	public async Task Day_InAnotherOrder_IsRefused(string field)
	{
		CultureInfo.CurrentCulture = new CultureInfo("en-US");
		var cut = await ReplaceAsync();
		await cut.Find(field).ChangeAsync(new() { Value = "03/14/2026" });

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains("write a date", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Opens the sample ingredient.
	/// </summary>
	/// <returns>The page with the open form.</returns>
	private async Task<IRenderedComponent<Ingredients>> OpenCarrotAsync()
	{
		Api.Answer($"GET {Ingredients}", Samples.Page(Samples.Ingredient()));
		Api.Answer($"GET {Ingredients}/{Samples.Id}", Samples.Ingredient());
		Api.Answer($"PUT {Ingredients}/{Samples.Id}", Samples.Ingredient());
		var cut = Render<Ingredients>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Carrot", StringComparison.Ordinal)).ConfigureAwait(false);
		await Button(cut, "Edit Carrot").ClickAsync(new()).ConfigureAwait(false);
		return cut;
	}

	/// <summary>
	/// Opens the replacement of the sample observation.
	/// </summary>
	/// <returns>The page with the open form.</returns>
	private async Task<IRenderedComponent<Observations>> ReplaceAsync()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page(Samples.Observation()));
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		Api.Answer($"POST api/v1/admin/retail/observations/{Samples.Id}/replacement", Samples.Observation());
		var cut = Render<Observations>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("5400000000000", StringComparison.Ordinal)).ConfigureAwait(false);
		await Button(cut, "Replace price of 5400000000000").ClickAsync(new()).ConfigureAwait(false);
		return cut;
	}
	#endregion
}
