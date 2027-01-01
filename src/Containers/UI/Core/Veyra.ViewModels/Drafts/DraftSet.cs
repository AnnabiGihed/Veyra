namespace Veyra.ViewModels.Drafts;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : A set of the running workout. It is filled in beforehand, so only a ticked set counts as done.
/// </summary>
/// <param name="Values">The weight, repetitions, time or distance.</param>
/// <param name="IsDone">Whether the person ticked it.</param>
public sealed record DraftSet(ExerciseSet Values, bool IsDone);
