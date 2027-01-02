namespace Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The explanation of an exercise in one language. It is general information that no professional reviewed.
/// </summary>
/// <param name="Code">The identifier in the list.</param>
/// <param name="What">What it is.</param>
/// <param name="Steps">How to do it, in order.</param>
/// <param name="Tip">What often goes wrong, or how to stay safe.</param>
public sealed record ExerciseText(string Code, string What, IReadOnlyList<string> Steps, string Tip);
