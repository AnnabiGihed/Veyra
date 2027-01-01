namespace Veyra.Shared.Tests.Components;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks the picker of one choice from a longer list.
/// </summary>
public sealed class SelectFieldTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// Two days to choose from.
	/// </summary>
	private static readonly Choice<DayOfWeek>[] Days = [new(DayOfWeek.Monday, "Monday"), new(DayOfWeek.Sunday, "Sunday")];
	#endregion

	#region Tests
	/// <summary>
	/// The chosen value is handed on.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Change_Choice_HandsOnItsValue()
	{
		var chosen = DayOfWeek.Monday;
		var field = Render<SelectField<DayOfWeek>>(parameters => parameters
			.Add(select => select.Choices, Days)
			.Add(select => select.Value, chosen)
			.Add(select => select.ValueChanged, value => chosen = value));

		await field.Find("select").ChangeAsync("1");

		Assert.Equal(DayOfWeek.Sunday, chosen);
	}

	/// <summary>
	/// A value that is not among the choices shows as empty instead of as another choice.
	/// </summary>
	[Fact]
	public void Render_ValueNotAmongChoices_LooksEmpty()
	{
		var field = Render<SelectField<DayOfWeek>>(parameters => parameters
			.Add(select => select.Choices, Days)
			.Add(select => select.Value, DayOfWeek.Friday));

		Assert.Equal("-1", field.Find("select").GetAttribute("value"));
		Assert.Equal(3, field.FindAll("option").Count);
	}
	#endregion
}
