namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries how long a dish keeps in one place.
/// </summary>
/// <param name="Kind">The place.</param>
/// <param name="Days">The days.</param>
public sealed record StorageRule(
	StorageKind Kind,
	int Days);
