namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One version of guidance.
/// </summary>
/// <param name="Number">The revision counter, starting at one.</param>
/// <param name="Content">What this revision of the guidance says.</param>
/// <param name="SavedAtUtc">The instant of saving.</param>
public sealed record GuidanceRevisionView(
	int Number,
	GuidanceContent Content,
	DateTimeOffset SavedAtUtc);
