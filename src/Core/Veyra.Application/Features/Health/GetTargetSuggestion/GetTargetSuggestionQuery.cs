namespace Veyra.Application.Features.Health.GetTargetSuggestion;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks whether the weight trend suggests other targets.
/// </summary>
public sealed record GetTargetSuggestionQuery : IQuery<TargetSuggestionView>;
