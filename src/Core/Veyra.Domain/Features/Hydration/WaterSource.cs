namespace Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : How a drink was logged.
/// </summary>
public enum WaterSource
{
	/// <summary>
	/// A typed amount.
	/// </summary>
	Custom = 0,

	/// <summary>
	/// One of the quick amounts.
	/// </summary>
	QuickAmount = 1,

	/// <summary>
	/// From a reminder.
	/// </summary>
	Reminder = 2,
}
