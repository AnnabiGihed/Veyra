namespace Veyra.Mobile.Device;

using Microsoft.Extensions.Logging;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends warnings and errors to Android's log, without any logged value.
/// </summary>
public sealed class AndroidLogProvider : ILoggerProvider
{
	#region ILoggerProvider Implementation
	/// <inheritdoc />
	public ILogger CreateLogger(string categoryName) => new AndroidLogger(categoryName);

	/// <inheritdoc />
	public void Dispose()
	{
		// Android's log holds nothing that has to be released.
	}
	#endregion
}
