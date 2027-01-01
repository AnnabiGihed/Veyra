namespace Veyra.Application.Features.Privacy.GetPrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the feature choices and consents of the signed-in account.
/// </summary>
public sealed record GetPrivacyQuery : IQuery<PrivacyOverview>;
