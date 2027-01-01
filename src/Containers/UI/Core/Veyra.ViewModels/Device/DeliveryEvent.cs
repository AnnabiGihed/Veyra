namespace Veyra.ViewModels.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is something that happened to an alarm while the app's encrypted files could not be written.
/// </summary>
/// <param name="Kind">What happened.</param>
/// <param name="RequestCode">The request code.</param>
/// <param name="StableId">The occurrence.</param>
/// <param name="UntilUtc">When a postponed alarm rings again.</param>
/// <param name="IsNotified">Whether the person was already told that a missed alarm did not get an answer.</param>
public sealed record DeliveryEvent(DeliveryEventKind Kind, int RequestCode, Guid StableId, DateTimeOffset? UntilUtc = null, bool IsNotified = false);
