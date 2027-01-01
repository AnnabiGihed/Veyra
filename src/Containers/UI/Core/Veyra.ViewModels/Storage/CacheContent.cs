namespace Veyra.ViewModels.Storage;

using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the content of the cache file, bound to the one account that may read it.
/// </summary>
/// <param name="AccountId">The account the answers belong to, so another account never reads them.</param>
/// <param name="Entries">The kept answers by the path they came from.</param>
public sealed record CacheContent(Guid AccountId, IReadOnlyDictionary<string, JsonElement> Entries);
