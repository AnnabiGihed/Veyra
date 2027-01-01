namespace Veyra.Application.Features.Health.PreviewGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks what applying the newest version would change.
/// </summary>
/// <param name="Id">The record.</param>
public sealed record PreviewGuidanceQuery(
	Guid Id) : IQuery<GuidancePreview>;
