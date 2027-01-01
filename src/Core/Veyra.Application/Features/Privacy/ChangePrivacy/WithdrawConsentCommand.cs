namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Withdraws consent for a purpose.
/// </summary>
/// <param name="Purpose">The purpose.</param>
public sealed record WithdrawConsentCommand(ConsentPurpose Purpose) : ICommand<PrivacyOverview>;
