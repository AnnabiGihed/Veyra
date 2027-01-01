namespace Veyra.Domain.Features.Activity;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : An exercise in the list people choose from. The code and the measure never change once released, because logged sets refer to them.
/// </summary>
/// <param name="Code">The stable code.</param>
/// <param name="Name">The name in every language.</param>
/// <param name="Area">The part of the body it trains.</param>
/// <param name="Measure">What its sets count.</param>
public sealed record GymExercise(string Code, LocalizedText Name, BodyArea Area, ExerciseMeasure Measure);
