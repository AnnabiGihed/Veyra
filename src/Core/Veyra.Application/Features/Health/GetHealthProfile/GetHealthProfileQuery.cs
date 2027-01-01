namespace Veyra.Application.Features.Health.GetHealthProfile;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the health profile.
/// </summary>
public sealed record GetHealthProfileQuery : IQuery<HealthProfileView>;
