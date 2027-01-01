namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks that a typed number is read with a comma or a dot and written in the chosen language.
/// </summary>
public sealed class NumberFieldTests : AppContext
{
	#region Tests
	/// <summary>
	/// Both decimal marks give the same number in every language.
	/// </summary>
	/// <param name="language">The chosen language.</param>
	/// <param name="typed">What is typed.</param>
	[Theory]
	[InlineData(AppLanguage.English, "2,50")]
	[InlineData(AppLanguage.English, "2.50")]
	[InlineData(AppLanguage.French, "2,50")]
	[InlineData(AppLanguage.French, "2.50")]
	[InlineData(AppLanguage.Dutch, "2,50")]
	[InlineData(AppLanguage.Dutch, "2.50")]
	public void Change_EitherDecimalMark_IsRead(AppLanguage language, string typed)
	{
		Use(language);
		decimal? read = null;
		var field = Render<NumberField<decimal?>>(parameters => parameters
			.Add(box => box.Label, "Amount")
			.Add(box => box.ValueChanged, value => read = value));

		field.Find("input").Change(typed);

		Assert.Equal(2.5m, read);
	}

	/// <summary>
	/// A saved number is written with the decimal mark of the language.
	/// </summary>
	/// <param name="language">The chosen language.</param>
	/// <param name="expected">The text in the field.</param>
	[Theory]
	[InlineData(AppLanguage.English, "1,89")]
	[InlineData(AppLanguage.French, "1,89")]
	[InlineData(AppLanguage.Dutch, "1,89")]
	public void Render_SavedNumber_FollowsTheLanguage(AppLanguage language, string expected)
	{
		Use(language);

		var field = Render<NumberField<decimal?>>(parameters => parameters.Add(box => box.Label, "Amount").Add(box => box.Value, 1.89m));

		Assert.Equal(expected, field.Find("input").GetAttribute("value"));
	}

	/// <summary>
	/// Text that is no number, or a fraction where a whole number belongs, is handed on as empty and said.
	/// </summary>
	/// <param name="typed">What is typed.</param>
	[Theory]
	[InlineData("abc")]
	[InlineData("2,5")]
	[InlineData("1.234,5")]
	public void Change_NoWholeNumber_IsEmptyAndSaid(string typed)
	{
		Use(AppLanguage.English);
		int? read = 4;
		var field = Render<NumberField<int?>>(parameters => parameters
			.Add(box => box.Label, "Minutes")
			.Add(box => box.Value, 4)
			.Add(box => box.ValueChanged, value => read = value));

		field.Find("input").Change(typed);

		Assert.Null(read);
		Assert.NotNull(field.Find("p.vy-not-a-number"));
	}

	/// <summary>
	/// A field that saves on each change keeps the saved number when the text is no number.
	/// </summary>
	[Fact]
	public void Change_SavedOnChangeWithoutNumber_IsNotHandedOn()
	{
		Use(AppLanguage.English);
		var calls = 0;
		var field = Render<NumberField<decimal?>>(parameters => parameters
			.Add(box => box.Label, "Price")
			.Add(box => box.IsSavedOnChange, true)
			.Add(box => box.ValueChanged, _ => calls++));

		field.Find("input").Change("abc");

		Assert.Equal(0, calls);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Words the app in a language before anything is rendered.
	/// </summary>
	/// <param name="language">The language.</param>
	private void Use(AppLanguage language)
	{
		UseFakes();
		Services.GetRequiredService<ILocalizer>().Use(language);
	}
	#endregion
}
