namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for a recommended sleep need.
/// </summary>
/// <param name="AgeGroup">The age group the person chose, or null when they were not asked.</param>
public sealed record RecommendSleepNeedRequest(SleepAgeGroup? AgeGroup);
