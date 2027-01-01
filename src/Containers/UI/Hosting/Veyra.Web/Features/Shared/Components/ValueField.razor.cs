namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Edits one number, day or moment as text with its label and its check, so that the form keeps what was typed
///               until it is right.
/// </summary>
/// <typeparam name="TValue">A decimal, double, int, DateOnly or DateTime, or the nullable form of one of them when it may stay empty.</typeparam>
public partial class ValueField<TValue>
{
	#region Fields
	/// <summary>
	/// What was typed, or nothing while the field shows the value it was given.
	/// </summary>
	private string? typed;

	/// <summary>
	/// The value that the field last knew, to notice one that the page replaced.
	/// </summary>
	private TValue? known;

	/// <summary>
	/// Whether the typed text is no value.
	/// </summary>
	private bool isUnreadable;

	/// <summary>
	/// Whether the field was emptied although its type always holds a value.
	/// </summary>
	private bool isEmptied;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the type that is read.
	/// </summary>
	private static Type Kind => Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);

	/// <summary>
	/// Gets the text of the input.
	/// </summary>
	private string Text => typed ?? BelgianText.Format(Value);

	/// <summary>
	/// Gets the keyboard to offer.
	/// </summary>
	private static string InputMode => Kind == typeof(decimal) || Kind == typeof(double) ? "decimal" : "text";

	/// <summary>
	/// Gets a value indicating whether the field may be saved.
	/// </summary>
	private bool IsValid => !isUnreadable && !isEmptied && !(Required && Value is null) && !IsOutOfRange;

	/// <summary>
	/// Gets a value indicating whether the number lies outside its bounds.
	/// </summary>
	private bool IsOutOfRange => Value is IConvertible number && (Min is not null || Max is not null)
		&& (number.ToDecimal(null) < Min || number.ToDecimal(null) > Max);

	/// <summary>
	/// Gets the words that say what to do.
	/// </summary>
	private string Message
	{
		get
		{
			if (isUnreadable)
			{
				return $"{Label}: {Expected()}";
			}

			return IsOutOfRange
				? $"{Label}: the value lies between {BelgianText.Format(Min)} and {BelgianText.Format(Max)}."
				: RequiredText ?? $"{Label} is required.";
		}
	}
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the words of the label.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the name and identifier of the input.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the number, day or moment that is edited, or <see langword="null"/> while the field is empty.
	/// </summary>
	[Parameter]
	public TValue? Value { get; set; }

	/// <summary>
	/// Gets or sets the announcement of a new value.
	/// </summary>
	[Parameter]
	public EventCallback<TValue?> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether a nullable value must be given.
	/// </summary>
	[Parameter]
	public bool Required { get; set; }

	/// <summary>
	/// Gets or sets the words shown when a needed value is missing.
	/// </summary>
	[Parameter]
	public string? RequiredText { get; set; }

	/// <summary>
	/// Gets or sets the lowest number.
	/// </summary>
	[Parameter]
	public decimal? Min { get; set; }

	/// <summary>
	/// Gets or sets the highest number.
	/// </summary>
	[Parameter]
	public decimal? Max { get; set; }
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		if (!EqualityComparer<TValue>.Default.Equals(Value, known))
		{
			known = Value;
			typed = null;
			isUnreadable = false;
			isEmptied = false;
		}
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Reads what was typed; only a readable text changes the value.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <returns>A task that completes when the page knows the value.</returns>
	private async Task ReadAsync(string? text)
	{
		typed = text ?? string.Empty;
		var trimmed = typed.Trim();
		var parsed = trimmed.Length == 0 ? null : BelgianText.Parse(trimmed, Kind);
		isUnreadable = trimmed.Length > 0 && parsed is null;
		isEmptied = trimmed.Length == 0 && default(TValue) is not null;
		if (!isUnreadable && !isEmptied)
		{
			known = parsed is null ? default : (TValue)parsed;
			await ValueChanged.InvokeAsync(known);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Words the form that a text must have.
	/// </summary>
	/// <returns>The words.</returns>
	private static string Expected()
	{
		if (Kind == typeof(DateOnly))
		{
			return "write a date as dd/mm/yyyy.";
		}

		if (Kind == typeof(DateTime))
		{
			return "write a date and time as dd/mm/yyyy hh:mm.";
		}

		return Kind == typeof(int)
			? "write a whole number without separators."
			: "write a number, with a comma or a dot before the decimals and no group separators.";
	}
	#endregion
}
