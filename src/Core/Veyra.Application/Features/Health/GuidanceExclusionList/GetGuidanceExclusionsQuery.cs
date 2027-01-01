namespace Veyra.Application.Features.Health.GuidanceExclusionList;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the vocabulary that guidance exclusions can use.
/// </summary>
public sealed record GetGuidanceExclusionsQuery : IQuery<IReadOnlyList<GuidanceExclusionEntry>>;
