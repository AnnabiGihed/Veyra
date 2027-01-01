namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A ready workout to start from, named in the language of the account.
/// </summary>
/// <param name="Code">The stable identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Exercises">The codes of its exercises, in order.</param>
public sealed record WorkoutView(string Code, string Name, IReadOnlyList<string> Exercises);
