namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that a length of time can be typed or slid, and that one outside the limits is refused.
/// </summary>
public sealed class DurationFieldTests : AppContext
{
	#region Tests
	/// <summary>
	/// A typed length is handed on in minutes; an unusable one is handed on as empty and explained.
	/// </summary>
	/// <param name="hours">The typed hours.</param>
	/// <param name="minutes">The typed minutes.</param>
	/// <param name="expected">The length, or null when it is refused.</param>
	[Theory]
	[InlineData("7", "50", 470)]
	[InlineData("7", "0", 420)]
	[InlineData("7", "", null)]
	[InlineData("7", "3o", null)]
	[InlineData("5", "0", 300)]
	[InlineData("11", "0", 660)]
	[InlineData("4", "59", null)]
	[InlineData("11", "1", null)]
	[InlineData("7", "60", null)]
	[InlineData("", "30", null)]
	[InlineData("2000000000", "0", null)]
	public void Type_HoursAndMinutes_AreReadAsOneLength(string hours, string minutes, int? expected)
	{
		var (field, lengths) = Open(480);

		field.Find("input.vy-hours").Change(hours);
		field.Find("input.vy-minutes").Change(minutes);

		Assert.Equal(expected, lengths[^1]);
		Assert.Equal(expected is null, field.FindAll(".vy-out-of-range").Count == 1);
	}

	/// <summary>
	/// What was typed stays in the fields while it is refused, and a usable value from outside replaces it.
	/// </summary>
	[Fact]
	public void Value_AfterRefusedText_ReplacesIt()
	{
		var (field, _) = Open(480);
		field.Find("input.vy-hours").Change("3");
		field.Render(parameters => parameters.Add(box => box.Value, null));
		Assert.Equal("3", field.Find("input.vy-hours").GetAttribute("value"));

		field.Render(parameters => parameters.Add(box => box.Value, 455));

		Assert.Equal("7", field.Find("input.vy-hours").GetAttribute("value"));
		Assert.Equal("35", field.Find("input.vy-minutes").GetAttribute("value"));
		Assert.Empty(field.FindAll(".vy-out-of-range"));
	}

	/// <summary>
	/// The slider hands on its position.
	/// </summary>
	[Fact]
	public void Slide_Position_IsHandedOn()
	{
		var (field, lengths) = Open(480);

		field.Find("input[type=range]").Input("495");

		Assert.Equal(495, Assert.Single(lengths));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Renders the field for 5 to 11 hours.
	/// </summary>
	/// <param name="value">The length at the start.</param>
	/// <returns>The field and the lengths it hands on.</returns>
	private (IRenderedComponent<DurationField> Field, List<int?> Lengths) Open(int value)
	{
		UseFakes();
		List<int?> lengths = [];
		var field = Render<DurationField>(parameters => parameters
			.Add(box => box.Label, "Sleep")
			.Add(box => box.Minimum, 300)
			.Add(box => box.Maximum, 660)
			.Add(box => box.Value, value)
			.Add(box => box.ValueChanged, lengths.Add));
		return (field, lengths);
	}
	#endregion
}
