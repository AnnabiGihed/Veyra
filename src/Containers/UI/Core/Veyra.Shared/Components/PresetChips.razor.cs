namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Offers ready values that fill in a field with one tap, so that typing is the exception.
///               The field stays next to it for any other value.
/// </summary>
/// <typeparam name="TValue">The value of the field.</typeparam>
public sealed partial class PresetChips<TValue>
{
	#region Parameters
	/// <summary>
	/// Gets or sets the name of the field for a screen reader.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the ready values.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public IEnumerable<Choice<TValue>> Choices { get; set; } = [];

	/// <summary>
	/// Gets or sets the value of the field, which marks the equal choice.
	/// </summary>
	[Parameter]
	public TValue? Value { get; set; }

	/// <summary>
	/// Gets or sets the callback for a tapped value.
	/// </summary>
	[Parameter]
	public EventCallback<TValue> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether nothing can be tapped.
	/// </summary>
	[Parameter]
	public bool IsDisabled { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether a tap fills in several fields, so that no choice stays marked.
	/// </summary>
	[Parameter]
	public bool FillsForm { get; set; }

	/// <summary>
	/// Gets or sets an extra style class.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether the field has this value.
	/// </summary>
	/// <param name="choice">The ready value.</param>
	/// <returns>The pressed state, or <see langword="null"/> for a button that only fills in a form.</returns>
	private string? PressedState(Choice<TValue> choice)
	{
		if (FillsForm)
		{
			return null;
		}

		return EqualityComparer<TValue>.Default.Equals(choice.Value, Value) ? "true" : "false";
	}
	#endregion
}
