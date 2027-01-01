namespace Veyra.ApiService.Tests.Features.Activity;

using Veyra.Application.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Forecasts rain on every day.
/// </summary>
internal sealed class RainyForecast : IWeatherForecast
{
	#region Constants
	/// <summary>
	/// The chance of rain forecast.
	/// </summary>
	private const int RainProbabilityPercent = 90;

	/// <summary>
	/// The temperature the fake forecast reports, in degrees Celsius.
	/// </summary>
	private const int TemperatureCelsius = 8;
	#endregion

	#region IWeatherForecast Implementation
	/// <inheritdoc />
	public Task<WeatherOutlook?> FindAsync(DateOnly day, CancellationToken cancellationToken) =>
		Task.FromResult<WeatherOutlook?>(new WeatherOutlook(TemperatureCelsius, RainProbabilityPercent));
	#endregion
}
