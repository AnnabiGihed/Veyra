namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds a checked price, optionally as the correction of an observation.
/// </summary>
/// <param name="ReplacedId">The observation corrected, or nothing.</param>
/// <param name="Price">The price.</param>
public sealed record SaveVerifiedPriceCommand(Guid? ReplacedId, VerifiedPrice Price) : ICommand<ObservationView>;
