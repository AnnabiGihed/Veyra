namespace Veyra.Shared.Tests.Components;

using Bunit;
using Veyra.Shared.Components;
using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that the body map colours the muscles an exercise works.
/// </summary>
public sealed class BodyMapTests : AppContext
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="BodyMapTests"/> class.
	/// </summary>
	public BodyMapTests() => UseFakes();
	#endregion

	#region Tests
	/// <summary>
	/// Every muscle is somewhere on the map, except the heart, which a guide only names.
	/// </summary>
	[Fact]
	public void Render_EveryMuscle_HasItsPlace() => Assert.All(Enum.GetValues<Muscle>().Except([Muscle.Heart]), muscle =>
	{
		var map = Render<BodyMap>(parameters => parameters.Add(body => body.Main, [muscle]).Add(body => body.Supporting, []));
		Assert.NotEmpty(map.FindAll(".vy-muscle-main"));
		Assert.Empty(map.FindAll(".vy-muscle-supporting"));
	});

	/// <summary>
	/// Helping muscles get a colour of their own.
	/// </summary>
	[Fact]
	public void Render_SupportingMuscle_IsMarkedApart()
	{
		var map = Render<BodyMap>(parameters => parameters.Add(body => body.Main, [Muscle.Chest]).Add(body => body.Supporting, [Muscle.Triceps]));
		Assert.NotEmpty(map.FindAll(".vy-muscle-main"));
		Assert.NotEmpty(map.FindAll(".vy-muscle-supporting"));
	}
	#endregion
}
