namespace Veyra.Application.Features.Health.ApplyGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Puts the newest version of guidance in force. Targets change only through a confirmed proposal.
/// </summary>
/// <param name="Id">The record.</param>
public sealed record ApplyGuidanceCommand(
	Guid Id) : ICommand<GuidanceView>;
