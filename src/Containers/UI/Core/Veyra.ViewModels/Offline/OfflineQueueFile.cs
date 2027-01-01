namespace Veyra.ViewModels.Offline;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the content of the encrypted action file, scoped to one account.
/// </summary>
/// <param name="Version">The layout version of the file.</param>
/// <param name="AccountId">The only account these actions may be sent for.</param>
/// <param name="Actions">The actions in the order they were recorded.</param>
public sealed record OfflineQueueFile(int Version, Guid AccountId, IReadOnlyList<OfflineAction> Actions);
