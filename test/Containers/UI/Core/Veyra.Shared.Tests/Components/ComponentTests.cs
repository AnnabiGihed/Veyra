namespace Veyra.Shared.Tests.Components;

using Bunit;
using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies the rings, chips and folds that the screens are built from.
/// </summary>
public sealed class ComponentTests : AppContext
{
	#region Ring Tests
	/// <summary>
	/// Verifies that the ring stops at full and draws nothing without a target.
	/// </summary>
	/// <param name="value">What is reached.</param>
	/// <param name="maximum">The target.</param>
	/// <param name="dash">The drawn part, or null for an empty ring.</param>
	[Theory]
	[InlineData(500, 2000, "25 100")]
	[InlineData(3000, 2000, "100 100")]
	[InlineData(500, 0, null)]
	public void ProgressRing_Value_DrawsReachedShare(int value, int maximum, string? dash)
	{
		var ring = Render<ProgressRing>(parameters => parameters.Add(part => part.Value, value).Add(part => part.Maximum, maximum));

		Assert.Equal(dash, ring.FindAll("circle.vy-ring-value").SingleOrDefault()?.GetAttribute("stroke-dasharray"));
	}
	#endregion

	#region Chip Tests
	/// <summary>
	/// Verifies that a chosen chip is added in the order of the choices, whatever order they were pressed in.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task MultiChips_EarlierChoiceAdded_KeepsOrderOfChoices()
	{
		IEnumerable<int>? chosen = null;
		var chips = Render<MultiChips<int>>(parameters => parameters
			.Add(part => part.Label, "Numbers")
			.Add(part => part.Choices, [new Choice<int>(1, "One"), new Choice<int>(2, "Two")])
			.Add(part => part.Values, [2])
			.Add(part => part.ValuesChanged, values => chosen = values));

		await chips.FindAll("input")[0].ChangeAsync(true);

		Assert.Equal([1, 2], chosen);
	}
	#endregion

	#region Fold Tests
	/// <summary>
	/// Verifies that a fold is closed until a record is chosen for editing.
	/// </summary>
	[Fact]
	public void Fold_RecordChosen_Opens()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		var fold = Render<Fold>(parameters => parameters.Add(part => part.Title, "Add"));
		Assert.False(fold.Find("details").HasAttribute("open"));

		fold.Render(parameters => parameters.Add(part => part.Edited, new object()));

		Assert.True(fold.Find("details").HasAttribute("open"));
	}
	#endregion
}
