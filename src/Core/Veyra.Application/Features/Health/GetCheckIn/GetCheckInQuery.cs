namespace Veyra.Application.Features.Health.GetCheckIn;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the check-in preference and history.
/// </summary>
public sealed record GetCheckInQuery : IQuery<CheckInView>;
