namespace Veyra.ApiService.Features.Sleep;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Carries what a recommended sleep need depends on and the server may not know.
/// </summary>
public sealed record RecommendSleepNeedRequest
{
	#region Properties
	/// <summary>
	/// Gets the age group of the person, or <see langword="null"/> to use the date of birth of the health profile. It is not
	/// stored, and the date of birth wins when both are known.
	/// </summary>
	public SleepAgeGroup? AgeGroup { get; init; }
	#endregion
}
