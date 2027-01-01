namespace Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Limits how many dates one request may read.
/// </summary>
public static class DateRange
{
	#region Constants
	/// <summary>
	/// The most dates of one request.
	/// </summary>
	public const int MaximumDays = 92;
	#endregion
}
