namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : States how long a cooked dish may be kept.
/// </summary>
/// <param name="Kind">Where it is kept.</param>
/// <param name="Days">The last day after cooking on which it may be eaten.</param>
public sealed record StorageRule(
	StorageKind Kind,
	int Days);
