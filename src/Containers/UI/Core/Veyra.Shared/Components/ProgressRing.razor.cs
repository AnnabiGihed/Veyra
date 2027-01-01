namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Draws how much of a daily target is reached as a ring. It is decoration: the screen always writes the same
///              numbers as text.
/// </summary>
public sealed partial class ProgressRing
{
	#region Parameters
	/// <summary>
	/// Gets or sets what is reached.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public decimal Value { get; set; }

	/// <summary>
	/// Gets or sets the target; zero or less draws an empty ring.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public decimal Maximum { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the ring is the main figure of the screen.
	/// </summary>
	[Parameter]
	public bool IsLarge { get; set; }

	/// <summary>
	/// Gets or sets what stands in the middle.
	/// </summary>
	[Parameter]
	public RenderFragment? ChildContent { get; set; }
	#endregion

	#region Properties
	/// <summary>
	/// Gets the reached share, from 0 to 100.
	/// </summary>
	private decimal Percentage => Maximum <= 0 ? 0 : Math.Clamp(Value / Maximum * 100, 0, 100);

	/// <summary>
	/// Gets the drawn and the open part of the circle, whose radius makes its length 100.
	/// </summary>
	private string Dash => string.Create(CultureInfo.InvariantCulture, $"{Percentage:0.#} 100");
	#endregion
}
