namespace Veyra.Application.Features.Sleep.GetSleepProfile;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the sleep profile.
/// </summary>
public sealed record GetSleepProfileQuery() : IQuery<SleepProfileView>;
