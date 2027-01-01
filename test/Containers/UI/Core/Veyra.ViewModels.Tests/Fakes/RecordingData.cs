namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Counts how often account data was removed.
/// </summary>
public sealed class RecordingData : ISessionBoundData
{
	#region Properties
	/// <summary>
	/// Gets the number of removals.
	/// </summary>
	public int ClearCount { get; private set; }
	#endregion

	#region ISessionBoundData Implementation
	/// <inheritdoc />
	public Task ClearAsync(CancellationToken cancellationToken)
	{
		ClearCount++;
		return Task.CompletedTask;
	}
	#endregion
}
