namespace Veyra.Application.Features.Activity.GetGymHistory;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The last time an exercise was done.
/// </summary>
/// <param name="Date">The local date.</param>
/// <param name="Exercise">The exercise with its sets.</param>
public sealed record LastExerciseView(DateOnly Date, DoneExercise Exercise);
