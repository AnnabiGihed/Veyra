namespace Veyra.Application.Features.Activity.GetGymHistory;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for what the person did in the gym lately.
/// </summary>
public sealed record GetGymHistoryQuery : IQuery<GymHistoryView>;
