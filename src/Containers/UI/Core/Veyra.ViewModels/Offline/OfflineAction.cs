namespace Veyra.ViewModels.Offline;

using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is one write recorded on the phone; its body keeps the operation identifier, so every send is the same
///               operation.
/// </summary>
/// <param name="OperationId">The stable identifier sent with every attempt.</param>
/// <param name="Kind">What it does.</param>
/// <param name="RecordedAtUtc">When the person acted; the seven-day limit counts from here.</param>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The route under the versioned root.</param>
/// <param name="Body">The request body exactly as it is sent.</param>
/// <param name="Label">What the person sees, such as a food name.</param>
/// <param name="State">How far it got.</param>
/// <param name="Code">Why it needs attention, or null.</param>
/// <param name="Attempts">How many sends failed for a passing reason.</param>
/// <param name="NextAttemptAtUtc">Not to be sent automatically before this instant, or null.</param>
public sealed record OfflineAction(
	Guid OperationId,
	OfflineActionKind Kind,
	DateTimeOffset RecordedAtUtc,
	string Method,
	string Path,
	JsonElement Body,
	string Label,
	OfflineActionState State,
	string? Code,
	int Attempts,
	DateTimeOffset? NextAttemptAtUtc);
