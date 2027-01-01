namespace Veyra.Application.Features.Health.GetBmi;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the body mass index.
/// </summary>
public sealed record GetBmiQuery : IQuery<BmiView>;
