namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what happened to a dose.
/// </summary>
/// <param name="Status">Whether the dose was taken or skipped.</param>
public sealed record MarkDoseRequest(
	DoseStatus Status);
