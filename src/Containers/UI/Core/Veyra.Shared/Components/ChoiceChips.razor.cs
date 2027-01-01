namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Offers a few choices, of which one counts, as chips that are all in sight.
/// </summary>
/// <typeparam name="TValue">The type of the choices.</typeparam>
public sealed partial class ChoiceChips<TValue>
	where TValue : notnull
{
	#region Parameters
	/// <summary>
	/// Gets or sets the name of the group.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the choices, in the order they are shown.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IEnumerable<Choice<TValue>> Choices { get; set; } = [];

	/// <summary>
	/// Gets or sets the chosen value; none is marked when it is not among the choices.
	/// </summary>
	[Parameter]
	public TValue Value { get; set; } = default!; // Every caller binds it.

	/// <summary>
	/// Gets or sets what receives the value the person chooses.
	/// </summary>
	[Parameter]
	public EventCallback<TValue> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the choice is locked.
	/// </summary>
	[Parameter]
	public bool IsDisabled { get; set; }

	/// <summary>
	/// Gets or sets further classes of the group.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The name that makes the browser treat the chips of this group, and no others, as one choice.
	/// </summary>
	private readonly string group = $"vy-{Guid.NewGuid():N}";
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a choice is the chosen one.
	/// </summary>
	/// <param name="choice">The choice.</param>
	/// <returns>Whether it has the current value.</returns>
	private bool IsChosen(Choice<TValue> choice) => EqualityComparer<TValue>.Default.Equals(choice.Value, Value);
	#endregion
}
