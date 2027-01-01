namespace Veyra.Infrastructure.Features.Weather;

using Veyra.Application.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives no forecast until a weather provider is chosen.
/// </summary>
public sealed class UnavailableWeatherForecast : IWeatherForecast
{
	#region IWeatherForecast Implementation
	/// <inheritdoc />
	public Task<WeatherOutlook?> FindAsync(DateOnly day, CancellationToken cancellationToken) => Task.FromResult<WeatherOutlook?>(null);
	#endregion
}
