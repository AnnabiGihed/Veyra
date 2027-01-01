namespace Veyra.Application.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Says whether a sleep need could be recommended.
/// </summary>
public enum SleepAdviceOutcome
{
	/// <summary>
	/// There is a recommendation.
	/// </summary>
	Recommended = 0,

	/// <summary>
	/// The age is unknown; the caller asks for the age group and tries again.
	/// </summary>
	AgeNeeded = 1,

	/// <summary>
	/// The person is under 13, for whom no range is offered.
	/// </summary>
	NotCovered = 2,
}
