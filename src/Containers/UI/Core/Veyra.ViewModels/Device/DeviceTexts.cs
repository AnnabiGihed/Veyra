namespace Veyra.ViewModels.Device;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the few words that Android shows outside the app's screens and that the app's resources do not have,
///               in the account's language.
/// </summary>
/// <param name="Snooze">The button that postpones a ringing alarm.</param>
/// <param name="Dismiss">The button that stops a ringing alarm.</param>
/// <param name="Snoozed">The notice of a postponed alarm; {0} is the time.</param>
/// <param name="AlarmChannel">The name of the alarm notification category.</param>
/// <param name="FallbackChannel">The name of the category of alarms that may come late.</param>
/// <param name="NoticeChannel">The name of the category of notices about alarms.</param>
/// <param name="AddWater">The quick action of a water reminder; {0} is the amount in millilitres.</param>
/// <param name="WaterSaved">The answer to the quick action; {0} is the amount in millilitres.</param>
/// <param name="RestoreNeeded">The notice that the alarms could not be read and need the app.</param>
/// <param name="OpenApp">The answer when the quick action cannot be recorded from outside the app.</param>
/// <param name="MissedTitle">The title of the notice of an alarm nobody answered.</param>
/// <param name="Missed">The text of that notice; {0} is the wake time.</param>
/// <param name="ExactAlarmsOff">The notice that Android no longer lets the alarms wake the person.</param>
/// <param name="HiddenReminder">What a locked screen shows instead of the text of a reminder.</param>
public sealed record DeviceTexts(
	string Snooze,
	string Dismiss,
	string Snoozed,
	string AlarmChannel,
	string FallbackChannel,
	string NoticeChannel,
	string AddWater,
	string WaterSaved,
	string RestoreNeeded,
	string OpenApp,
	string MissedTitle,
	string Missed,
	string ExactAlarmsOff,
	string HiddenReminder)
{
	#region Properties
	/// <summary>
	/// Gets the English words.
	/// </summary>
	private static DeviceTexts English { get; } = new(
		"Snooze",
		"Dismiss",
		"Alarm snoozed until {0}",
		"Wake alarm",
		"Late alarm",
		"Alarm notices",
		"Add {0} ml",
		"{0} ml added",
		"Unlock your phone and open Veyra to restore your alarms",
		"Open Veyra to record this",
		"Alarm missed",
		"Your {0} alarm got no answer",
		"Your alarms may not wake you. Open Veyra and allow alarms and reminders",
		"You have a reminder");

	/// <summary>
	/// Gets the French words.
	/// </summary>
	private static DeviceTexts French { get; } = new(
		"Répéter",
		"Arrêter",
		"Alarme reportée à {0}",
		"Réveil",
		"Réveil en retard",
		"Messages sur le réveil",
		"Ajouter {0} ml",
		"{0} ml ajoutés",
		"Déverrouillez le téléphone et ouvrez Veyra pour rétablir vos réveils",
		"Ouvrez Veyra pour l'enregistrer",
		"Réveil manqué",
		"Votre réveil de {0} est resté sans réponse",
		"Vos réveils risquent de ne pas sonner. Ouvrez Veyra et autorisez les alarmes et rappels",
		"Vous avez un rappel");

	/// <summary>
	/// Gets the Dutch words.
	/// </summary>
	private static DeviceTexts Dutch { get; } = new(
		"Uitstellen",
		"Uitzetten",
		"Wekker uitgesteld tot {0}",
		"Wekker",
		"Late wekker",
		"Meldingen over de wekker",
		"{0} ml toevoegen",
		"{0} ml toegevoegd",
		"Ontgrendel je telefoon en open Veyra om je wekkers te herstellen",
		"Open Veyra om dit te noteren",
		"Wekker gemist",
		"Je wekker van {0} is niet beantwoord",
		"Je wekkers maken je misschien niet wakker. Open Veyra en sta wekkers en herinneringen toe",
		"Je hebt een herinnering");
	#endregion

	#region Public Methods
	/// <summary>
	/// Picks the words of a language.
	/// </summary>
	/// <param name="language">The account's language.</param>
	/// <returns>The words.</returns>
	public static DeviceTexts For(AppLanguage language) => language switch
	{
		AppLanguage.French => French,
		AppLanguage.Dutch => Dutch,
		_ => English,
	};
	#endregion
}
