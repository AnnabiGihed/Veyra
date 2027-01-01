namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Switches a feature off and keeps its history.
/// </summary>
/// <param name="Feature">The feature.</param>
public sealed record DisableFeatureCommand(VeyraFeature Feature) : ICommand<PrivacyOverview>;
