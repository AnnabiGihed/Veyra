namespace Veyra.Application.Features.Activity.GetExerciseList;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : An exercise to choose from.
/// </summary>
/// <param name="Code">The stable code to log it with.</param>
/// <param name="Name">The name.</param>
/// <param name="Area">The part of the body it trains.</param>
/// <param name="Measure">What its sets count.</param>
public sealed record ExerciseView(string Code, string Name, BodyArea Area, ExerciseMeasure Measure);
