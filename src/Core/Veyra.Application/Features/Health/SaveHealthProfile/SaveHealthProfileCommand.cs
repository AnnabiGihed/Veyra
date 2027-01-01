namespace Veyra.Application.Features.Health.SaveHealthProfile;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the health profile.
/// </summary>
/// <param name="Details">The declared details.</param>
/// <param name="ExpectedVersion">The version that was read; zero for the first save.</param>
public sealed record SaveHealthProfileCommand(
	HealthProfileDetails Details,
	int ExpectedVersion) : ICommand<HealthProfileView>;
