namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a number between a button for less and a button for more. In a gym that is quicker than a keyboard.
/// </summary>
public sealed partial class StepField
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
	/// Gets or sets the name of the field.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Label { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the number, or <see langword="null"/> when nothing is filled in.
	/// </summary>
	[Parameter]
	public decimal? Value { get; set; }

	/// <summary>
	/// Gets or sets the callback for a changed number.
	/// </summary>
	[Parameter]
	public EventCallback<decimal?> ValueChanged { get; set; }

	/// <summary>
	/// Gets or sets how much one tap changes.
	/// </summary>
	[Parameter]
	public decimal Step { get; set; } = 1;

	/// <summary>
	/// Gets or sets the lowest number.
	/// </summary>
	[Parameter]
	public decimal Minimum { get; set; }

	/// <summary>
	/// Gets or sets the highest number.
	/// </summary>
	[Parameter]
	public decimal Maximum { get; set; } = int.MaxValue;

	/// <summary>
	/// Gets or sets an extra style class.
	/// </summary>
	[Parameter]
	public string? Class { get; set; }
	#endregion

	#region Event Handlers
	/// <summary>
	/// Moves the number by one tap. An empty field starts from nothing.
	/// </summary>
	/// <param name="difference">The change.</param>
	/// <returns>A task that completes when the parent handled it.</returns>
	private Task MoveAsync(decimal difference) => ChangeAsync((Value ?? 0) + difference);

	/// <summary>
	/// Passes a number on within the limits.
	/// </summary>
	/// <param name="value">The wanted number.</param>
	/// <returns>A task that completes when the parent handled it.</returns>
	private Task ChangeAsync(decimal? value) =>
		ValueChanged.InvokeAsync(value is { } number ? Math.Clamp(number, Minimum, Maximum) : null);
	#endregion
}
