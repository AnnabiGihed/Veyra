namespace Veyra.Application.Features.Retail.Imports;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Imports one part of a price source.
/// </summary>
/// <param name="Source">The source.</param>
/// <param name="Partition">The part.</param>
public sealed record ImportPricesCommand(string Source, string Partition) : ICommand<ImportRunView>;
