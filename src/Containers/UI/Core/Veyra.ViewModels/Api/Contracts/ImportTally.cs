namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What happened to the records of an import.
/// </summary>
/// <param name="Imported">Records that were stored.</param>
/// <param name="Known">Records that were already there.</param>
/// <param name="Refused">Records that were not allowed or whose feature is off.</param>
public sealed record ImportTally(
	int Imported,
	int Known,
	int Refused);
