namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Chooses how long to rest after each set of an exercise.
/// </summary>
public sealed partial class RestField
{
	#region Static Instances
	/// <summary>
	/// The usual rests in seconds, from a short pause to a long one after heavy sets.
	/// </summary>
	private static readonly int[] UsualRests = [30, 45, 60, 90, 120, 180, 240, 300];
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the rest in seconds, or <see langword="null"/> for none.
	/// </summary>
	[Parameter]
	public int? Value { get; set; }

	/// <summary>
	/// Gets or sets the callback for another rest.
	/// </summary>
	[Parameter]
	public EventCallback<int?> ValueChanged { get; set; }
	#endregion

	#region Properties
	/// <summary>
	/// Gets the rests to choose from.
	/// </summary>
	private IEnumerable<Choice<int?>> Rests =>
		UsualRests.Select(rest => new Choice<int?>(rest, SetText.Duration(rest) ?? string.Empty)).Prepend(new Choice<int?>(null, T("Common.None")));
	#endregion
}
