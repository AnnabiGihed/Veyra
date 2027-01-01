namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Recommends a sleep need and says what it rests on, so that the person can judge it. It is general guidance
///               for healthy people and no medical advice.
/// </summary>
/// <param name="AgeGroup">The age group whose range applies.</param>
/// <param name="MinimumMinutes">The start of the range of the age group.</param>
/// <param name="MaximumMinutes">The end of the range of the age group.</param>
/// <param name="RecommendedMinutes">The recommended sleep a night, inside the range.</param>
/// <param name="NightsLogged">The usable nights of the last weeks, also when they were too few.</param>
/// <param name="Pattern">How the person slept, or <see langword="null"/> when only the age counts.</param>
public sealed record SleepRecommendation(
	SleepAgeGroup AgeGroup,
	int MinimumMinutes,
	int MaximumMinutes,
	int RecommendedMinutes,
	int NightsLogged,
	SleepPattern? Pattern);
