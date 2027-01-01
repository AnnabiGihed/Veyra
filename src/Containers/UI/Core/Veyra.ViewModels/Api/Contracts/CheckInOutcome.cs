namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person answered about a topic.
/// </summary>
public enum CheckInOutcome
{
	/// <summary>
	/// The person talked it over with a professional.
	/// </summary>
	Discussed = 0,

	/// <summary>
	/// The person does not want to deal with it now.
	/// </summary>
	NotNow = 1,

	/// <summary>
	/// The person intends to take it up.
	/// </summary>
	Planned = 2,
}
