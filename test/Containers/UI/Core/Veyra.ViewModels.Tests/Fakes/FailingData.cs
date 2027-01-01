namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is account data that cannot be removed until told otherwise.
/// </summary>
public sealed class FailingData : ISessionBoundData
{
	#region Properties
	/// <summary>
	/// Gets or sets a value indicating whether removing fails.
	/// </summary>
	public bool IsFailing { get; set; } = true;
	#endregion

	#region ISessionBoundData Implementation
	/// <inheritdoc />
	public Task ClearAsync(CancellationToken cancellationToken) =>
		IsFailing ? Task.FromException(new IOException("Locked.")) : Task.CompletedTask;
	#endregion
}
