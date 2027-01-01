namespace Veyra.Application.Features.Setup;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lists what the account still has to fill in. It names steps only, never a value or a reason.
/// </summary>
/// <param name="Missing">The unfinished steps in the order to ask them; empty when everything needed is there.</param>
public sealed record SetupView(IReadOnlyList<SetupStep> Missing);
