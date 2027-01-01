namespace Veyra.Application.Features.Health.ListGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for all professional guidance.
/// </summary>
public sealed record ListGuidanceQuery : IQuery<IReadOnlyList<GuidanceView>>;
