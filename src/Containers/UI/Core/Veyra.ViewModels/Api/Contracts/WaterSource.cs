namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : How a drink was logged.
/// </summary>
public enum WaterSource
{
	/// <summary>
	/// An amount typed in.
	/// </summary>
	Custom = 0,

	/// <summary>
	/// One of the one-tap amounts.
	/// </summary>
	QuickAmount = 1,

	/// <summary>
	/// Recorded from a reminder.
	/// </summary>
	Reminder = 2,
}
