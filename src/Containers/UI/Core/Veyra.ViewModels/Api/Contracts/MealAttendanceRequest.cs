namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether a meal is cooked.
/// </summary>
/// <param name="State">What happens at the meal.</param>
/// <param name="ExpectedRevision">The revision that was read.</param>
public sealed record MealAttendanceRequest(
	MealAttendance State,
	int ExpectedRevision);
