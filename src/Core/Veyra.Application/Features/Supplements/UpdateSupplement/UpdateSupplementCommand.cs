namespace Veyra.Application.Features.Supplements.UpdateSupplement;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes an item.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Details">The new details.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateSupplementCommand(
	Guid Id,
	SupplementDetails Details,
	int ExpectedVersion) : ICommand<SupplementView>;
