namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The numbers of a nutrition target.
/// </summary>
/// <param name="Kcal">The energy per day in kilocalories.</param>
/// <param name="ProteinGrams">The protein per day.</param>
/// <param name="WaterMl">The water per day in millilitres.</param>
public sealed record TargetValues(
	int Kcal,
	int ProteinGrams,
	int WaterMl);
