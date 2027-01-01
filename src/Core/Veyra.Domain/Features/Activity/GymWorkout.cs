namespace Veyra.Domain.Features.Activity;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A ready workout: exercises that go together, to start from without choosing each one.
/// </summary>
/// <param name="Code">The stable code.</param>
/// <param name="Name">The name in every language.</param>
/// <param name="Exercises">The codes of the exercises, in order.</param>
public sealed record GymWorkout(string Code, LocalizedText Name, IReadOnlyList<string> Exercises);
