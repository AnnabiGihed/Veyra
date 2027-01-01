namespace Veyra.Application.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Looks up the forecast of a day. No provider is chosen yet.
/// </summary>
public interface IWeatherForecast
{
	#region Methods
	/// <summary>
	/// Looks up the forecast.
	/// </summary>
	/// <param name="day">The day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The forecast, or null when none is available.</returns>
	Task<WeatherOutlook?> FindAsync(DateOnly day, CancellationToken cancellationToken);
	#endregion
}
