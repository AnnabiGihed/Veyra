namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says how far an import run got.
/// </summary>
public enum ImportState
{
	/// <summary>
	/// Still reading.
	/// </summary>
	Running = 0,

	/// <summary>
	/// Finished.
	/// </summary>
	Succeeded = 1,

	/// <summary>
	/// Stopped by a failure.
	/// </summary>
	Failed = 2,

	/// <summary>
	/// Asked for and waiting for the jobs host.
	/// </summary>
	Pending = 3,
}
