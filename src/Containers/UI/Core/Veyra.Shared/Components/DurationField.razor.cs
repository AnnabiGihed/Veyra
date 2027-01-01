namespace Veyra.Shared.Components;

using System.Globalization;
using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Is a field for a length of time that is typed in hours and minutes or set with a slider. A length outside
///               the limits is handed on as empty, so that it is never saved.
/// </summary>
public sealed partial class DurationField
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the texts of the chosen language.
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
	/// Gets or sets the shortest accepted length in minutes.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public int Minimum { get; set; }

	/// <summary>
	/// Gets or sets the longest accepted length in minutes.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public int Maximum { get; set; }

	/// <summary>
	/// Gets or sets the distance between two positions of the slider in minutes; any minute can be typed.
	/// </summary>
	[Parameter]
	public int Step { get; set; } = 15;

	/// <summary>
	/// Gets or sets the length in minutes, or <see langword="null"/> while what was typed cannot be used.
	/// </summary>
	[Parameter]
	public int? Value { get; set; }

	/// <summary>
	/// Gets or sets what receives the length after the person changed it.
	/// </summary>
	[Parameter]
	public EventCallback<int?> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets further classes of the group.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The name that ties the explanation to the inputs.
	/// </summary>
	private readonly string problemId = $"vy-{Guid.NewGuid():N}";

	/// <summary>
	/// The typed hours.
	/// </summary>
	private int? hours;

	/// <summary>
	/// The typed minutes, or null when they are empty or no number; that is never taken for zero, which would save another length.
	/// </summary>
	private int? minutes;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether what was typed is no length within the limits.
	/// </summary>
	private bool IsRefused => Read() is null;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		// Without a value the typed text stays, so that the person can correct it.
		if (Value is { } value && value != Read())
		{
			hours = value / LengthText.MinutesPerHour;
			minutes = value % LengthText.MinutesPerHour;
		}
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Takes the typed hours.
	/// </summary>
	/// <param name="typed">The hours, or null when the field is empty or no number.</param>
	/// <returns>A task that completes when the length was handed on.</returns>
	private Task SetHoursAsync(int? typed)
	{
		hours = typed;
		return ValueChanged.InvokeAsync(Read());
	}

	/// <summary>
	/// Takes the typed minutes.
	/// </summary>
	/// <param name="typed">The minutes, or null when the field is empty or no number.</param>
	/// <returns>A task that completes when the length was handed on.</returns>
	private Task SetMinutesAsync(int? typed)
	{
		minutes = typed;
		return ValueChanged.InvokeAsync(Read());
	}

	/// <summary>
	/// Takes the position of the slider.
	/// </summary>
	/// <param name="change">The position in minutes.</param>
	/// <returns>A task that completes when the length was handed on.</returns>
	private Task SlideAsync(ChangeEventArgs change) =>
		int.TryParse(change.Value?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var position)
			? ValueChanged.InvokeAsync(position)
			: Task.CompletedTask;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the two fields as one length.
	/// </summary>
	/// <returns>The minutes, or <see langword="null"/> when they are no length within the limits.</returns>
	private int? Read()
	{
		if (hours is not { } wholeHours || minutes is not { } restMinutes
			|| wholeHours > Maximum / LengthText.MinutesPerHour || restMinutes >= LengthText.MinutesPerHour)
		{
			return null;
		}

		var total = (wholeHours * LengthText.MinutesPerHour) + restMinutes;
		return total >= Minimum && total <= Maximum ? total : null;
	}

	/// <summary>
	/// Writes a length of time in hours and minutes.
	/// </summary>
	/// <param name="length">The length in minutes.</param>
	/// <returns>The text.</returns>
	private string Write(int length) => LengthText.Of(Words, length);
	#endregion
}
