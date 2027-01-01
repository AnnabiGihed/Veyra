namespace Veyra.Application.Features.Operations;

using System.Security.Cryptography;
using System.Text.Json;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Identifies an action that a phone may send again (ADR-0017).
/// </summary>
/// <param name="OperationId">The identifier the phone chose before the first attempt.</param>
/// <param name="CommandKind">The stable name of the kind of action.</param>
/// <param name="Fingerprint">The hash of the request.</param>
/// <param name="RecordedAtUtc">The instant the person acted, as the phone reports it.</param>
public sealed record ReplayableOperation(Guid OperationId, string CommandKind, string Fingerprint, DateTimeOffset RecordedAtUtc)
{
	#region Factory Methods
	/// <summary>
	/// Describes an action by its request.
	/// </summary>
	/// <typeparam name="TRequest">The request type, whose name must stay stable while replays are valid.</typeparam>
	/// <param name="operationId">The identifier the phone chose.</param>
	/// <param name="recordedAtUtc">The instant the person acted.</param>
	/// <param name="request">The request without the operation identifier; equal requests give equal fingerprints.</param>
	/// <returns>The operation, with the name of the request type as its kind.</returns>
	public static ReplayableOperation Create<TRequest>(Guid operationId, DateTimeOffset recordedAtUtc, TRequest request) =>
		new(
			operationId,
			typeof(TRequest).Name,
			Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(request))),
			recordedAtUtc);
	#endregion

	#region Public Methods
	/// <summary>
	/// Checks whether the action waited longer than the submission limit.
	/// </summary>
	/// <param name="now">The current moment.</param>
	/// <returns><see langword="true"/> when the server must refuse it.</returns>
	public bool IsExpiredAt(DateTimeOffset now) => now - RecordedAtUtc > OperationReceipt.SubmissionLimit;
	#endregion
}
