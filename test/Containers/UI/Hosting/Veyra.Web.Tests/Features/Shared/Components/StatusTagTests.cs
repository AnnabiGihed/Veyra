namespace Veyra.Web.Tests.Features.Shared.Components;

using Bunit;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that the same colour always asks for the same attention and that the words stay.
/// </summary>
public sealed class StatusTagTests : BunitContext
{
	#region Tone Tests
	/// <summary>
	/// Verifies the tone of every catalog state and of one this site does not know.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <param name="expected">The tone.</param>
	[Theory]
	[InlineData(CatalogStatus.Published, StatusTone.Good)]
	[InlineData(CatalogStatus.Draft, StatusTone.Waiting)]
	[InlineData((CatalogStatus)99, StatusTone.Neutral)]
	public void ToneOf_CatalogStatus_ReturnsTone(CatalogStatus status, StatusTone expected) =>
		Assert.Equal(expected, StatusTag.ToneOf(status));

	/// <summary>
	/// Verifies that a price in quarantine waits for staff.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <param name="expected">The tone.</param>
	[Theory]
	[InlineData(ObservationStatus.Accepted, StatusTone.Good)]
	[InlineData(ObservationStatus.Quarantined, StatusTone.Waiting)]
	[InlineData((ObservationStatus)99, StatusTone.Neutral)]
	public void ToneOf_ObservationStatus_ReturnsTone(ObservationStatus status, StatusTone expected) =>
		Assert.Equal(expected, StatusTag.ToneOf(status));

	/// <summary>
	/// Verifies that a failed import stands out.
	/// </summary>
	/// <param name="state">The state.</param>
	/// <param name="expected">The tone.</param>
	[Theory]
	[InlineData(ImportState.Succeeded, StatusTone.Good)]
	[InlineData(ImportState.Running, StatusTone.Waiting)]
	[InlineData(ImportState.Failed, StatusTone.Bad)]
	[InlineData((ImportState)99, StatusTone.Neutral)]
	public void ToneOf_ImportState_ReturnsTone(ImportState state, StatusTone expected) =>
		Assert.Equal(expected, StatusTag.ToneOf(state));
	#endregion

	#region Markup Tests
	/// <summary>
	/// Verifies that the state is written out and not only coloured.
	/// </summary>
	[Fact]
	public void Render_Tone_WritesTheState()
	{
		var tag = Render<StatusTag>(parameters => parameters.Add(part => part.Text, "Failed").Add(part => part.Tone, StatusTone.Bad));

		Assert.Equal("Failed", tag.Find("span.status-bad").TextContent);
	}
	#endregion
}
