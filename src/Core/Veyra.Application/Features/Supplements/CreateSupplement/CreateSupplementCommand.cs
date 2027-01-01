namespace Veyra.Application.Features.Supplements.CreateSupplement;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds an item.
/// </summary>
/// <param name="Details">The entered details.</param>
public sealed record CreateSupplementCommand(
	SupplementDetails Details) : ICommand<SupplementView>;
