namespace Veyra.Application.Features.Setup.GetSetup;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks what the signed-in account still has to fill in.
/// </summary>
public sealed record GetSetupQuery : IQuery<SetupView>;
