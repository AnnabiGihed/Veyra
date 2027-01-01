namespace Veyra.Application.Features.Shopping.Skip;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ends a trip as not shopped.
/// </summary>
/// <param name="Id">The list.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record SkipShoppingTripCommand(Guid Id, int ExpectedVersion) : ICommand<SkippedTripView>;
