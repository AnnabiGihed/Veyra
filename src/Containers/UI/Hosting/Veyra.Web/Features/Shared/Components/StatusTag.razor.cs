namespace Veyra.Web.Features.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Shows a state as a coloured label. The words carry the meaning; the colour only helps to scan a list.
/// </summary>
public sealed partial class StatusTag
{
	#region Parameters
	/// <summary>
	/// Gets or sets the words of the state.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public string Text { get; set; } = string.Empty;

	/// <summary>
	/// Gets or sets the attention that the state asks for.
	/// </summary>
	[Parameter]
	public StatusTone Tone { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds the tone of a catalog record.
	/// </summary>
	/// <param name="status">The state of the record.</param>
	/// <returns>The tone; a state this site does not know yet is neutral.</returns>
	public static StatusTone ToneOf(CatalogStatus status) => status switch
	{
		CatalogStatus.Published => StatusTone.Good,
		CatalogStatus.Draft => StatusTone.Waiting,
		_ => StatusTone.Neutral,
	};

	/// <summary>
	/// Finds the tone of a price observation.
	/// </summary>
	/// <param name="status">The state of the observation.</param>
	/// <returns>The tone; a state this site does not know yet is neutral.</returns>
	public static StatusTone ToneOf(ObservationStatus status) => status switch
	{
		ObservationStatus.Accepted => StatusTone.Good,
		ObservationStatus.Quarantined => StatusTone.Waiting,
		_ => StatusTone.Neutral,
	};

	/// <summary>
	/// Finds the tone of an import run.
	/// </summary>
	/// <param name="state">The state of the run.</param>
	/// <returns>The tone; a state this site does not know yet is neutral.</returns>
	public static StatusTone ToneOf(ImportState state) => state switch
	{
		ImportState.Succeeded => StatusTone.Good,
		ImportState.Running => StatusTone.Waiting,
		ImportState.Failed => StatusTone.Bad,
		_ => StatusTone.Neutral,
	};
	#endregion
}
