namespace Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What the app knows about a listed exercise in every language.
/// </summary>
/// <param name="Code">The identifier in the list.</param>
/// <param name="Equipment">What it needs.</param>
/// <param name="Main">The muscles it is done for. A stretch or a class can have none.</param>
/// <param name="Supporting">The muscles that help.</param>
/// <param name="Drawing">The name its two drawings share, or <see langword="null"/> when no open drawing shows this movement.</param>
public sealed record ExerciseFacts(string Code, ExerciseEquipment Equipment, IReadOnlyList<Muscle> Main, IReadOnlyList<Muscle> Supporting, string? Drawing = null);
