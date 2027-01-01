namespace Veyra.Application.Features.Retail.Imports;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Runs the imports that were asked for and are waiting.
/// </summary>
public sealed record ImportPendingPricesCommand : ICommand;
