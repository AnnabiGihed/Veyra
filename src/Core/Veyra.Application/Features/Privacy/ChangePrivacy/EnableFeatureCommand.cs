namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Switches a feature on.
/// </summary>
/// <param name="Feature">The feature.</param>
public sealed record EnableFeatureCommand(VeyraFeature Feature) : ICommand<PrivacyOverview>;
