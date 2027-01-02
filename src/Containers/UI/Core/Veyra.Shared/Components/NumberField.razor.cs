namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is a field for a number that is written in the chosen language and read with a comma or a dot. A browser
///              number input follows the language of the browser and can drop a typed comma, so a text input is used.
/// </summary>
/// <typeparam name="TValue">A nullable number, <c>decimal?</c> or <c>int?</c>, so that an empty field stays empty.</typeparam>
public sealed partial class NumberField<TValue>
{
	#region Constants
	/// <summary>
	/// Writes up to nine decimals and no grouping, so that the text can be read back unchanged.
	/// </summary>
	private const string Plain = "0.#########";
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the texts and the culture of the chosen language.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the visible name of the field.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the number, or <see langword="null"/> while the field is empty or cannot be read.
	/// </summary>
	[Parameter]
	public TValue Value { get; set; } = default!; // A nullable number, whose default is an empty field.

	/// <summary>
	/// Gets or sets what receives the number after the person changed the field.
	/// </summary>
	[Parameter]
	public EventCallback<TValue> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets what the field is for, or <see langword="null"/> when its name says enough.
	/// </summary>
	[Parameter]
	public string? Note { get; set; }

	/// <summary>
	/// Gets or sets how the saved number is written; money has two decimals.
	/// </summary>
	[Parameter]
	public string Format { get; set; } = Plain;

	/// <summary>
	/// Gets or sets a value indicating whether text that is no number is not handed on at all, for a field that saves on
	/// each change and would otherwise remove the saved number.
	/// </summary>
	[Parameter]
	public bool IsSavedOnChange { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the field belongs to something that is not filled in completely, which a
	/// screen reader then says.
	/// </summary>
	[Parameter]
	public bool IsIncomplete { get; set; }

	/// <summary>
	/// Gets or sets further attributes of the input, such as a class or whether it is disabled.
	/// </summary>
	[Parameter(CaptureUnmatchedValues = true)]
	public IReadOnlyDictionary<string, object>? Attributes { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The text in the input; what was typed stays as it is while it means the current value.
	/// </summary>
	private string text = string.Empty;

	/// <summary>
	/// The culture the text was written in, so that a change of language rewrites it.
	/// </summary>
	private CultureInfo? written;

	/// <summary>
	/// Tells whether the typed text is not a number this field accepts.
	/// </summary>
	private bool isInvalid;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether only whole numbers are accepted.
	/// </summary>
	private static bool IsWhole => Nullable.GetUnderlyingType(typeof(TValue)) == typeof(int);
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		var isStillTyped = isInvalid && Value is null;
		if (isStillTyped || (Equals(written, Words.Culture) && Equals(Read(text), Value)))
		{
			return;
		}

		isInvalid = false;
		written = Words.Culture;
		text = (Value as IFormattable)?.ToString(Format, Words.Culture) ?? string.Empty;
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Reads what was typed and hands it on; text that is no number is handed on as empty, so that it is never saved.
	/// </summary>
	/// <param name="change">The change of the input.</param>
	/// <returns>A task that completes when the number was handed on.</returns>
	private Task ChangeAsync(ChangeEventArgs change)
	{
		text = change.Value?.ToString() ?? string.Empty;
		written = Words.Culture;
		var value = Read(text);
		isInvalid = value is null && !string.IsNullOrWhiteSpace(text);
		if (isInvalid && IsSavedOnChange)
		{
			return Task.CompletedTask;
		}

		return ValueChanged.InvokeAsync((TValue)value!); // Unboxing null gives the empty value of a nullable number.
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a number with either a comma or a dot as the decimal mark. Grouped thousands are refused, because they cannot
	/// be told apart from decimals.
	/// </summary>
	/// <param name="typed">The text.</param>
	/// <returns>The number boxed as the type of the field, or <see langword="null"/> when the text is none.</returns>
	private static object? Read(string typed)
	{
		var plain = typed.Trim().Replace(',', '.');
		if (!decimal.TryParse(plain, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
		{
			return null;
		}

		if (!IsWhole)
		{
			return value;
		}

		return value == decimal.Truncate(value) && value <= int.MaxValue ? (object)decimal.ToInt32(value) : null;
	}
	#endregion
}
