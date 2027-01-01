namespace Veyra.Application.Features.Sleep.RecommendSleepNeed;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for a recommended sleep need. Nothing is stored.
/// </summary>
/// <param name="AgeGroup">The age group the person named, used only when no health profile tells the age.</param>
public sealed record RecommendSleepNeedQuery(SleepAgeGroup? AgeGroup) : IQuery<SleepAdvice>;
