namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries how late a person runs.
/// </summary>
/// <param name="Date">The plan date.</param>
/// <param name="MinutesLate">How far behind, 1 to 240 minutes.</param>
public sealed record RunningLateRequest(
	DateOnly Date,
	int MinutesLate);
