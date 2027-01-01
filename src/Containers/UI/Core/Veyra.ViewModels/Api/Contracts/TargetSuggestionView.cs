namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The adaptive suggestion, if the trend asks for one. Nothing is stored.
/// </summary>
/// <param name="Suggestion">The change the weight trend suggests, or <see langword="null"/> when the target still fits.</param>
public sealed record TargetSuggestionView(
	TargetCandidate? Suggestion);
