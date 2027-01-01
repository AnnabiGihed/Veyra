namespace Veyra.Application.Features.Health.ReviseGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves a new version of guidance.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="Content">The advice.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record ReviseGuidanceCommand(
	Guid Id,
	GuidanceContent Content,
	int ExpectedVersion) : ICommand<GuidanceView>;
