namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A gym exercise to choose from, named in the language of the account.
/// </summary>
/// <param name="Code">The stable identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Area">The part of the body it trains.</param>
/// <param name="Measure">How it is measured.</param>
public sealed record ExerciseView(string Code, string Name, BodyArea Area, ExerciseMeasure Measure);
