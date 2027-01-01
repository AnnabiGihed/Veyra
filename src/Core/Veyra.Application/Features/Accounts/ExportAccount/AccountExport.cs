namespace Veyra.Application.Features.Accounts.ExportAccount;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a complete copy of the account data.
/// </summary>
/// <param name="CreatedAtUtc">The instant the copy was made.</param>
/// <param name="Sections">The records per module.</param>
public sealed record AccountExport(DateTimeOffset CreatedAtUtc, IReadOnlyDictionary<string, object> Sections);
