namespace Veyra.Application.Features.Today;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of the Today view.
/// </summary>
public static class TodayErrors
{
	#region Static Instances
	/// <summary>
	/// The date lies outside the days that can be read.
	/// </summary>
	public static readonly Error DateOutOfRange = new("Today.Date.OutOfRange", "Today answers dates from 366 days back to 14 days ahead.");
	#endregion
}
