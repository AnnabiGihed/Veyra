namespace Veyra.Application.Features.Notifications.Sources;

using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Setup;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Proposes a weekly reminder while a feature that is on misses values. The text does not say what is missing,
///               because a notification can be read on a locked phone.
/// </summary>
/// <remarks>
/// It uses the check-in category and brings its own text: an app of an earlier version would refuse to save its
/// notification settings with a category it does not know.
/// </remarks>
/// <param name="setup">Finds the unfinished steps.</param>
/// <param name="catalog">Reads the language of the account.</param>
public sealed class SetupReminderSource(SetupStatusReader setup, CatalogReader catalog) : IReminderSource
{
	#region Static Instances
	/// <summary>
	/// The text of the notification.
	/// </summary>
	private static readonly LocalizedText Text = new(
		"Some information is missing. Open Veyra to complete your setup.",
		"Il manque des informations. Ouvrez Veyra pour terminer la configuration.",
		"Er ontbreekt informatie. Open Veyra om de instelling af te ronden.");

	/// <summary>
	/// The local time of the reminder, apart from the health check-in on Monday.
	/// </summary>
	private static readonly TimeOnly LateMorning = new(11, 0);
	#endregion

	#region IReminderSource Implementation
	/// <inheritdoc />
	public VeyraFeature? Feature => null;

	/// <inheritdoc />
	public async Task<IReadOnlyList<ReminderCandidate>> ReadAsync(ReminderWindow window, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(window);
		var sundays = window.Dates().Where(date => date.DayOfWeek == DayOfWeek.Sunday).ToList();
		if (sundays.Count == 0)
		{
			return [];
		}

		// An account without any feature chose to use none of them for now, so it is left alone.
		var missing = await setup.ListMissingAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
		if (missing.All(step => step == SetupStep.Features))
		{
			return [];
		}

		var language = await catalog.LanguageAsync(window.AccountId, cancellationToken).ConfigureAwait(false);
		return
		[
			.. sundays.Select(date => new ReminderCandidate(
				ReminderCategory.CheckIn,
				window.At(date, LateMorning),
				window.AccountId.Value,
				0,
				"Setup",
				Text.For(language))),
		];
	}
	#endregion
}
