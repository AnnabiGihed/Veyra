namespace Veyra.ViewModels.Tests.Fakes;

using Microsoft.Extensions.Logging;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps what was logged, so that a test can check that a failure leaves a trace without personal data.
/// </summary>
/// <typeparam name="T">The type that logs.</typeparam>
public sealed class RecordingLogger<T> : ILogger<T>
{
	#region Properties
	/// <summary>
	/// Gets the formatted messages, each followed by the text of an attached exception when there is one.
	/// </summary>
	public IList<string> Entries { get; } = [];
	#endregion

	#region ILogger Implementation
	/// <inheritdoc />
	public IDisposable? BeginScope<TState>(TState state)
		where TState : notnull => null;

	/// <inheritdoc />
	public bool IsEnabled(LogLevel logLevel) => true;

	/// <inheritdoc />
	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		ArgumentNullException.ThrowIfNull(formatter);
		Entries.Add(formatter(state, exception) + exception);
	}
	#endregion
}
