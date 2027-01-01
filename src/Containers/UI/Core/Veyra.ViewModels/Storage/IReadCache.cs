namespace Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Keeps the last answers of the API so that screens can be read without a connection; losing it loses nothing.
/// </summary>
public interface IReadCache
{
	#region Methods
	/// <summary>
	/// Reads a kept answer.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="key">The path the answer came from.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer, or null when none is kept.</returns>
	Task<T?> ReadAsync<T>(string key, CancellationToken cancellationToken)
		where T : class;

	/// <summary>
	/// Keeps an answer.
	/// </summary>
	/// <typeparam name="T">The answer type.</typeparam>
	/// <param name="key">The path the answer came from.</param>
	/// <param name="value">The answer.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the answer is kept.</returns>
	Task WriteAsync<T>(string key, T value, CancellationToken cancellationToken)
		where T : class;
	#endregion
}
