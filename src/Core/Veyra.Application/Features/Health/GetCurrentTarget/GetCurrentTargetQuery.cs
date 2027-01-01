namespace Veyra.Application.Features.Health.GetCurrentTarget;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the confirmed target.
/// </summary>
public sealed record GetCurrentTargetQuery : IQuery<TargetView>;
