namespace Veyra.Application.Features.Sleep.DeleteSleepLog;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes a logged night.
/// </summary>
/// <param name="Id">The night.</param>
public sealed record DeleteSleepLogCommand(Guid Id) : ICommand;
