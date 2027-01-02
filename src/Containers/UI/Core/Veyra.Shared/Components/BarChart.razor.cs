namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Compares a few values as bars that can be chosen. The screen writes the value of the chosen bar as
///               text.
/// </summary>
public sealed partial class BarChart
{
	#region Constants
	/// <summary>
	/// The bars from one written label to the next; a phone has no room for more.
	/// </summary>
	public const int BarsPerLabel = 3;

	/// <summary>
	/// The lowest visible bar in percent, so that a small value is not mistaken for nothing.
	/// </summary>
	private const decimal LowestHeight = 4;
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets what the chart shows, for screen readers.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the bars, from left to right.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IReadOnlyList<ChartBar> Bars { get; set; } = [];

	/// <summary>
	/// Gets or sets the position of the chosen bar.
	/// </summary>
	[Parameter]
	public int Chosen { get; set; }

	/// <summary>
	/// Gets or sets what happens when another bar is chosen.
	/// </summary>
	[Parameter]
	public EventCallback<int> ChosenChanged { get; set; }
	#endregion

	#region Private Helpers
	/// <summary>
	/// Calculates the height of a bar. The axis starts at zero, so that twice the value is twice the height.
	/// </summary>
	/// <param name="bar">The bar.</param>
	/// <returns>The height in percent of the highest bar, written for CSS.</returns>
	private string HeightOf(ChartBar bar)
	{
		var highest = Bars.Max(other => other.Value);
		var height = bar.Value <= 0 ? 0 : Math.Max(bar.Value / highest * 100, LowestHeight);
		return height.ToString("0.#", CultureInfo.InvariantCulture);
	}
	#endregion
}
