namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A changed gym routine with the version it was read with.
/// </summary>
/// <param name="Routine">The new content.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateGymRoutineRequest(GymRoutineRequest Routine, int ExpectedVersion);
