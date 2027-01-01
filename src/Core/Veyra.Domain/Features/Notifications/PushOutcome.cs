namespace Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says what became of one attempt to send a sync hint. Values are stored, so new ones are only appended.
/// </summary>
public enum PushOutcome
{
	/// <summary>
	/// The provider accepted the hint.
	/// </summary>
	Sent = 0,

	/// <summary>
	/// Push is not switched on.
	/// </summary>
	Skipped = 1,

	/// <summary>
	/// The hint could not be sent.
	/// </summary>
	Failed = 2,
}
