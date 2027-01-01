namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the state of an import run.
/// </summary>
public enum ImportState
{
	/// <summary>
	/// Running.
	/// </summary>
	Running = 0,

	/// <summary>
	/// Succeeded.
	/// </summary>
	Succeeded = 1,

	/// <summary>
	/// Failed.
	/// </summary>
	Failed = 2,

	/// <summary>
	/// Pending.
	/// </summary>
	Pending = 3,
}
