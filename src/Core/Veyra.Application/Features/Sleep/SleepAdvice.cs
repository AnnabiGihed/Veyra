namespace Veyra.Application.Features.Sleep;

using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Answers the question how much sleep a person needs.
/// </summary>
/// <param name="Outcome">Whether there is a recommendation, and why not.</param>
/// <param name="Recommendation">The recommendation, or <see langword="null"/> for every outcome but <see cref="SleepAdviceOutcome.Recommended"/>.</param>
public sealed record SleepAdvice(SleepAdviceOutcome Outcome, SleepRecommendation? Recommendation);
