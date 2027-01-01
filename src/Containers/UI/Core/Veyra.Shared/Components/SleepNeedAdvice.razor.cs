namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a recommended sleep need with what it rests on, or asks for the age it depends on.
/// </summary>
public sealed partial class SleepNeedAdvice
{
	#region Constants
	/// <summary>
	/// The weekly loss worth a sentence; less is within the accuracy of logged nights.
	/// </summary>
	private const int NotableLossMinutes = 30;
	#endregion

	#region Injected Services
	/// <summary>
	/// Gets or sets the texts of the chosen language.
	/// </summary>
	[Inject]
	private ILocalizer Words { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets the answer of the server.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public SleepAdvice Advice { get; set; } = default!; // Every caller sets it.

	/// <summary>
	/// Gets or sets the age group the person chose, or null when they were not asked.
	/// </summary>
	[Parameter]
	public SleepAgeGroup? AgeGroup { get; set; }

	/// <summary>
	/// Gets or sets what receives the age group the person chooses.
	/// </summary>
	[Parameter]
	public EventCallback<SleepAgeGroup> OnAgeGroup { get; set; }

	/// <summary>
	/// Gets or sets what happens when the person wants the recommended sleep.
	/// </summary>
	[Parameter]
	public EventCallback OnUse { get; set; }

	/// <summary>
	/// Gets or sets a value indicating whether the form already holds the recommended sleep.
	/// </summary>
	[Parameter]
	public bool IsUsed { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// The name that makes the browser treat the age groups as one choice.
	/// </summary>
	private readonly string radioGroupName = $"vy-{Guid.NewGuid():N}";
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes a length of time in hours and minutes.
	/// </summary>
	/// <param name="length">The length in minutes.</param>
	/// <returns>The text.</returns>
	private string Write(int length) => LengthText.Of(Words, length);
	#endregion
}
