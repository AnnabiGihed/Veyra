namespace Veyra.Mobile.Device;

using Microsoft.Extensions.Logging;
using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Writes the entries of one category to Android's log, keeping only what <see cref="LogLine"/> allows.
/// </summary>
/// <param name="category">Who logs.</param>
public sealed class AndroidLogger(string category) : ILogger
{
	#region Constants
	/// <summary>
	/// The tag of every line.
	/// </summary>
	private const string Tag = "Veyra";
	#endregion

	#region ILogger Implementation
	/// <inheritdoc />
	public IDisposable? BeginScope<TState>(TState state)
		where TState : notnull => null;

	/// <inheritdoc />
	public bool IsEnabled(LogLevel logLevel) => logLevel is >= LogLevel.Warning and < LogLevel.None;

	/// <inheritdoc />
	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		if (!IsEnabled(logLevel))
		{
			return;
		}

		var line = LogLine.For(category, state, exception);
		if (logLevel == LogLevel.Warning)
		{
			Android.Util.Log.Warn(Tag, line);
		}
		else
		{
			Android.Util.Log.Error(Tag, line);
		}
	}
	#endregion
}
