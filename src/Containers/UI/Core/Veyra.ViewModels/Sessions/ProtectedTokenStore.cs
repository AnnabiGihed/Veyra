namespace Veyra.ViewModels.Sessions;

using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the session in a protected file.
/// </summary>
/// <param name="file">The token file.</param>
public sealed class ProtectedTokenStore(IProtectedFile file) : ITokenStore
{
	#region Fields
	/// <summary>
	/// The store.
	/// </summary>
	private readonly JsonFile<StoredSession> store = new(file);
	#endregion

	#region ITokenStore Implementation
	/// <inheritdoc />
	public Task<StoredSession?> ReadAsync(CancellationToken cancellationToken) => store.ReadAsync(cancellationToken);

	/// <inheritdoc />
	public Task WriteAsync(StoredSession session, CancellationToken cancellationToken) => store.WriteAsync(session, cancellationToken);

	/// <inheritdoc />
	public Task DeleteAsync(CancellationToken cancellationToken) => store.DeleteAsync(cancellationToken);
	#endregion
}
