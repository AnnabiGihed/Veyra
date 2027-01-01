namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says roughly where the phone is, to look for shops nearby. It is used once and never stored or logged.
/// </summary>
/// <param name="Latitude">The latitude in degrees, WGS 84; about a kilometre of precision is enough.</param>
/// <param name="Longitude">The longitude in degrees, WGS 84.</param>
public sealed record CoarsePosition(double Latitude, double Longitude);
