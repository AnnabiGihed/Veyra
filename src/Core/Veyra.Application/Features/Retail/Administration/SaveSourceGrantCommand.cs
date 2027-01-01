namespace Veyra.Application.Features.Retail.Administration;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records the decision about a price source.
/// </summary>
/// <param name="Name">The source.</param>
/// <param name="Details">The decision.</param>
/// <param name="ExpectedVersion">The version that was read; 0 before the first decision.</param>
public sealed record SaveSourceGrantCommand(string Name, GrantDetails Details, int ExpectedVersion) : ICommand<SourceView>;
