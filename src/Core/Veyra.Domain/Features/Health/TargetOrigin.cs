namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What determined a target.
/// </summary>
public enum TargetOrigin
{
	/// <summary>
	/// The calculation alone.
	/// </summary>
	Calculated = 0,

	/// <summary>
	/// The calculation within limits from professional guidance.
	/// </summary>
	Professional = 1,
}
