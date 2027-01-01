namespace Veyra.ViewModels.Reminders;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the phone needs to post one reminder without the network.
/// </summary>
/// <param name="RequestCode">The request code of the pending intent.</param>
/// <param name="Id">The stable identifier.</param>
/// <param name="Category">The category, which selects the notification channel; water gets the quick-add action.</param>
/// <param name="AtUtc">When to post it.</param>
/// <param name="Title">The title in the person's language.</param>
/// <param name="Body">The text in the person's language.</param>
public sealed record ReminderRegistration(
	int RequestCode,
	Guid Id,
	ReminderCategory Category,
	DateTimeOffset AtUtc,
	string Title,
	string Body);
