namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Offers choices, of which any number counts, as chips that are all in sight.
/// </summary>
/// <typeparam name="TValue">The type of the choices.</typeparam>
public sealed partial class MultiChips<TValue>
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
	/// Gets or sets the chosen values.
	/// </summary>
	[Parameter]
	public IEnumerable<TValue> Values { get; set; } = [];

	/// <summary>
	/// Gets or sets what receives every chosen value after a change, in the order of the choices.
	/// </summary>
	[Parameter]
	public EventCallback<IEnumerable<TValue>> ValuesChanged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the choice is locked. A list with a value that is not among the choices must be
	/// locked, because a change would drop that value.
	/// </summary>
	[Parameter]
	public bool IsDisabled { get; set; }

	/// <summary>
	/// Gets or sets what a screen reader says for a choice whose text is an abbreviation.
	/// </summary>
	[Parameter]
	public Func<TValue, string>? Spoken { get; set; }

	/// <summary>
	/// Gets or sets further classes of the group.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }

	/// <summary>
	/// Gets or sets further classes of the box around the chips.
	/// </summary>
	[Parameter]
	public string? ChipsClass { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Hands on the list with one choice added or removed.
	/// </summary>
	/// <param name="value">The choice.</param>
	/// <param name="isChosen">Whether it counts from now on.</param>
	/// <returns>A task that completes when the list was handed on.</returns>
	private Task ChangeAsync(TValue value, bool isChosen)
	{
		var chosen = Values.ToHashSet();
		_ = isChosen ? chosen.Add(value) : chosen.Remove(value);
		return ValuesChanged.InvokeAsync(Choices.Select(choice => choice.Value).Where(chosen.Contains).ToList());
	}
	#endregion
}
