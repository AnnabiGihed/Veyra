namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The adaptive suggestion, if the trend asks for one. Nothing is stored.
/// </summary>
/// <param name="Suggestion">The suggested values, or null.</param>
public sealed record TargetSuggestionView(
	TargetCandidate? Suggestion);
