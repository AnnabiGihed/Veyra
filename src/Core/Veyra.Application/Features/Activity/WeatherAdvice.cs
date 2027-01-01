namespace Veyra.Application.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The forecast with its advice.
/// </summary>
/// <param name="Outlook">The forecast.</param>
/// <param name="Indoor">The indoor options.</param>
public sealed record WeatherAdvice(
	WeatherOutlook Outlook,
	IReadOnlyList<IndoorAdvice> Indoor);
