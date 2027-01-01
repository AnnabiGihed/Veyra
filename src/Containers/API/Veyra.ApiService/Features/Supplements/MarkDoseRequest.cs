namespace Veyra.ApiService.Features.Supplements;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what happened to a dose.
/// </summary>
public sealed record MarkDoseRequest
{
	#region Properties
	/// <summary>
	/// Gets whether the dose was taken or skipped.
	/// </summary>
	[Required]
	public required DoseStatus Status { get; init; }
	#endregion
}
