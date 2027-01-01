namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Writes a log entry for Android's log, which other tools can read: only the message template and the kind of
///               failure, never a value, so that no personal or health data, token or alarm text reaches it.
/// </summary>
public static class LogLine
{
	#region Public Methods
	/// <summary>
	/// Makes the line of an entry.
	/// </summary>
	/// <param name="category">Who logged it.</param>
	/// <param name="state">The logged state; only its message template is used.</param>
	/// <param name="exception">The failure, of which only the type is named.</param>
	/// <returns>The line.</returns>
	public static string For(string category, object? state, Exception? exception)
	{
		var template = state is IEnumerable<KeyValuePair<string, object?>> values
			? values.FirstOrDefault(value => string.Equals(value.Key, "{OriginalFormat}", StringComparison.Ordinal)).Value as string
			: null;
		var failure = exception is null ? string.Empty : $" [{exception.GetType().Name}]";
		return $"{category}: {template ?? "(message withheld)"}{failure}";
	}
	#endregion
}
