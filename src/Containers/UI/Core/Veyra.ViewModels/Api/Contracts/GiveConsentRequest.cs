namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the consent of a person.
/// </summary>
/// <param name="TextVersion">The version of the consent text the person read.</param>
public sealed record GiveConsentRequest(
	string TextVersion);
