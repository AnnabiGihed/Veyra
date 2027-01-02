namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A gym workout the person saved to start again and again.
/// </summary>
/// <param name="Id">The identifier of the routine.</param>
/// <param name="Name">The name.</param>
/// <param name="Note">A reminder for the workout, or <see langword="null"/>.</param>
/// <param name="Exercises">The exercises, in order.</param>
/// <param name="Version">The version for the next change.</param>
public sealed record GymRoutineView(Guid Id, string Name, string? Note, IReadOnlyList<RoutineExercise> Exercises, int Version);
