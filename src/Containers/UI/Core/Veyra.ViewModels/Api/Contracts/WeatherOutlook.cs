namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The forecast of a day.
/// </summary>
/// <param name="TemperatureCelsius">The expected highest temperature.</param>
/// <param name="RainProbabilityPercent">The chance of rain.</param>
public sealed record WeatherOutlook(
	int TemperatureCelsius,
	int RainProbabilityPercent);
