namespace Veyra.Application.Features.Health.RecordGuidance;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records new guidance as a draft.
/// </summary>
/// <param name="Content">The advice.</param>
public sealed record RecordGuidanceCommand(
	GuidanceContent Content) : ICommand<GuidanceView>;
