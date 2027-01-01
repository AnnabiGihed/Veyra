namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Runs a failed import again.
/// </summary>
/// <param name="RunId">The failed run.</param>
public sealed record RetryImportCommand(Guid RunId) : ICommand<ImportRunView>;
