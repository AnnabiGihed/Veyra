namespace Veyra.Application.Features.Health.EndGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Ends guidance.
/// </summary>
/// <param name="Id">The record.</param>
public sealed record EndGuidanceCommand(
	Guid Id) : ICommand<GuidanceView>;
