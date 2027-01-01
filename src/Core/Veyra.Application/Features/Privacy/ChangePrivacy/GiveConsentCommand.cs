namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records consent for a purpose.
/// </summary>
/// <param name="Purpose">The purpose.</param>
/// <param name="TextVersion">The version of the text the person read.</param>
public sealed record GiveConsentCommand(ConsentPurpose Purpose, string TextVersion) : ICommand<PrivacyOverview>;
