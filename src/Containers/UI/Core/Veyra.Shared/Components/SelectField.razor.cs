namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Offers a longer list, of which one choice counts, in the phone's own picker. A list drawn by the page inside
///               a label gets every tap twice and is hard to scroll on a phone.
/// </summary>
/// <typeparam name="TValue">The type of the choices.</typeparam>
public sealed partial class SelectField<TValue>
	where TValue : notnull
{
	#region Parameters
	/// <summary>
	/// Gets or sets the visible name of the field.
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
	/// Gets or sets the chosen value; the field looks empty when it is not among the choices.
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
	/// Gets or sets what the field is for, or <see langword="null"/> when its name says enough.
	/// </summary>
	[Parameter]
	public string? Note { get; set; }

	/// <summary>
	/// Gets or sets further classes of the picker.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The choices as they are drawn; the picker answers with a place in this list.
	/// </summary>
	private List<Choice<TValue>> choices = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the place of the chosen value, or -1 when it is not among the choices.
	/// </summary>
	private int Index => choices.FindIndex(choice => EqualityComparer<TValue>.Default.Equals(choice.Value, Value));
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnParametersSet() => choices = Choices.ToList();
	#endregion

	#region Event Handlers
	/// <summary>
	/// Hands on the value at the chosen place.
	/// </summary>
	/// <param name="change">The change of the picker.</param>
	/// <returns>A task that completes when the value was handed on.</returns>
	private Task ChangeAsync(ChangeEventArgs change) =>
		int.TryParse(change.Value?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var position) && position < choices.Count
			? ValueChanged.InvokeAsync(choices[position].Value)
			: Task.CompletedTask;
	#endregion
}
