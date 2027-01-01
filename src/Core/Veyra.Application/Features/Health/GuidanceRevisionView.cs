namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One version of guidance.
/// </summary>
/// <param name="Number">The number.</param>
/// <param name="Content">The content.</param>
/// <param name="SavedAtUtc">The instant of saving.</param>
public sealed record GuidanceRevisionView(
	int Number,
	GuidanceContent Content,
	DateTimeOffset SavedAtUtc);
