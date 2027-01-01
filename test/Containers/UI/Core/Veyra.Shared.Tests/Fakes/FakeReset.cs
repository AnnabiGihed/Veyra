namespace Veyra.Shared.Tests.Fakes;

using Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the reset of a phone and can fail as a removal of files can.
/// </summary>
public sealed class FakeReset : IDeviceReset
{
	#region Properties
	/// <summary>
	/// Gets how often a reset was asked for.
	/// </summary>
	public int Calls { get; private set; }

	/// <summary>
	/// Gets or sets how many of the first calls fail.
	/// </summary>
	public int FailingCalls { get; set; }
	#endregion

	#region IDeviceReset Implementation
	/// <inheritdoc />
	public Task ResetAsync(CancellationToken cancellationToken)
	{
		Calls++;
		return Calls <= FailingCalls ? Task.FromException(new IOException("A file is in use.")) : Task.CompletedTask;
	}
	#endregion
}
