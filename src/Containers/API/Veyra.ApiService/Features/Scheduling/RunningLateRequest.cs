namespace Veyra.ApiService.Features.Scheduling;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries how late a person runs.
/// </summary>
public sealed record RunningLateRequest
{
	#region Properties
	/// <summary>
	/// Gets the plan date.
	/// </summary>
	[Required]
	public required DateOnly Date { get; init; }

	/// <summary>
	/// Gets how far behind, 1 to 240 minutes.
	/// </summary>
	[Required]
	public required int MinutesLate { get; init; }
	#endregion
}
