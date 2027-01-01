namespace Veyra.Application.Features.Health.ProposeTarget;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calculates targets and stores them as a proposal when eligible.
/// </summary>
public sealed record ProposeTargetCommand : ICommand<TargetProposalView>;
