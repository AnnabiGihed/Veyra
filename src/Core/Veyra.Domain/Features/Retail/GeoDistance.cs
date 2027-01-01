namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Measures the distance over the earth between two positions with the haversine formula.
/// </summary>
public static class GeoDistance
{
	#region Constants
	/// <summary>
	/// The mean radius of the Earth in kilometres.
	/// </summary>
	private const double EarthRadiusKm = 6371;

	/// <summary>
	/// The degrees in a half turn, used to convert degrees to radians.
	/// </summary>
	private const double HalfTurnDegrees = 180;
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the distance in kilometres.
	/// </summary>
	/// <param name="latitude">The latitude of the first position.</param>
	/// <param name="longitude">The longitude of the first position.</param>
	/// <param name="otherLatitude">The latitude of the second position.</param>
	/// <param name="otherLongitude">The longitude of the second position.</param>
	/// <returns>The great circle distance.</returns>
	public static double Kilometres(double latitude, double longitude, double otherLatitude, double otherLongitude)
	{
		var north = Radians(otherLatitude - latitude);
		var east = Radians(otherLongitude - longitude);
		var chord = Square(Math.Sin(north / 2)) + (Math.Cos(Radians(latitude)) * Math.Cos(Radians(otherLatitude)) * Square(Math.Sin(east / 2)));
		return 2 * EarthRadiusKm * Math.Asin(Math.Min(1, Math.Sqrt(chord)));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Turns degrees into radians.
	/// </summary>
	/// <param name="degrees">The angle.</param>
	/// <returns>The angle in radians.</returns>
	private static double Radians(double degrees) => degrees * Math.PI / HalfTurnDegrees;

	/// <summary>
	/// Squares a number.
	/// </summary>
	/// <param name="value">The number.</param>
	/// <returns>The square.</returns>
	private static double Square(double value) => value * value;
	#endregion
}
