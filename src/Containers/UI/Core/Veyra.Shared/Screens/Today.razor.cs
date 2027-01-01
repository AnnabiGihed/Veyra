namespace Veyra.Shared.Screens;

using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the modules that are on, with the next alarm, routines, meals and progress.
/// </summary>
public partial class Today
{
	#region Static Instances
	/// <summary>
	/// The warnings someone must see without opening the alarms screen.
	/// </summary>
	private static readonly AlarmWarning[] Problems =
		[AlarmWarning.AlarmMissed, AlarmWarning.RestoreRequired, AlarmWarning.UpdateRequired, AlarmWarning.SoundOff, AlarmWarning.ExactAlarmsOff];
	#endregion

	#region Private Helpers
	/// <summary>
	/// Tells whether a task is done; a tick that still waits to be sent counts before the saved state.
	/// </summary>
	/// <param name="task">The task.</param>
	/// <returns>Whether the person sees it as completed.</returns>
	private bool IsDone(OccurrenceView task) => Model.PendingCompletion(task.StableId) ?? task.CompletedAtUtc is not null;
	#endregion
}
