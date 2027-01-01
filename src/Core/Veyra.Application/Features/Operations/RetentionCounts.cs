namespace Veyra.Application.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Counts what a retention run removed.
/// </summary>
/// <param name="Receipts">Operation receipts.</param>
/// <param name="Challenges">Sign-in challenges.</param>
/// <param name="Sessions">Device sessions.</param>
/// <param name="Proposals">Schedule proposals.</param>
/// <param name="PushAttempts">The push attempts removed.</param>
/// <param name="PushDevices">The push devices whose session ended.</param>
public sealed record RetentionCounts(int Receipts, int Challenges, int Sessions, int Proposals, int PushAttempts, int PushDevices);
