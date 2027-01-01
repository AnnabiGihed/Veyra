namespace Veyra.Application.Features.Operations.Cleanup;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes records past their retention.
/// </summary>
public sealed record RunRetentionCleanupCommand : ICommand<RetentionCounts>;
