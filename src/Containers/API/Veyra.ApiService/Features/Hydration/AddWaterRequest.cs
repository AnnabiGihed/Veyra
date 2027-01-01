namespace Veyra.ApiService.Features.Hydration;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable drink.
/// </summary>
public sealed record AddWaterRequest
{
	#region Properties
	/// <summary>
	/// Gets the identifier the phone chose.
	/// </summary>
	[Required]
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the person acted.
	/// </summary>
	[Required]
	public required DateTimeOffset RecordedAtUtc { get; init; }

	/// <summary>
	/// Gets the instant of drinking.
	/// </summary>
	[Required]
	public required DateTimeOffset ConsumedAtUtc { get; init; }

	/// <summary>
	/// Gets the amount.
	/// </summary>
	[Required]
	public required int AmountMl { get; init; }

	/// <summary>
	/// Gets how it was logged.
	/// </summary>
	[Required]
	public required WaterSource Source { get; init; }
	#endregion
}
