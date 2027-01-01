namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says that Health Connect could not be read, which is different from finding no records.
/// </summary>
/// <param name="message">What could not be read, without any health data.</param>
public sealed class HealthReadException(string message) : IOException(message);
