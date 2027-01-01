namespace Veyra.Shared.Screens;

using Veyra.ViewModels.Alarms;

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
}
