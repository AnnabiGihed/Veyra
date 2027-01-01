namespace Veyra.Application.Features.Privacy;

using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the state of one consent.
/// </summary>
/// <param name="Purpose">The purpose.</param>
/// <param name="IsGiven">Whether the consent stands.</param>
/// <param name="GivenAtUtc">The instant it was given, or <see langword="null"/> when it does not stand.</param>
/// <param name="CurrentTextVersion">The version of the text to show and accept.</param>
public sealed record ConsentState(ConsentPurpose Purpose, bool IsGiven, DateTimeOffset? GivenAtUtc, string CurrentTextVersion);
