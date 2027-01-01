namespace Veyra.ViewModels.Privacy;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the one place of the consent and privacy texts shown in the app, as the owner approved them.
/// </summary>
public static class ConsentTexts
{
	#region Constants
	/// <summary>
	/// The version of these texts; consent is recorded against it and must equal the server's current version.
	/// </summary>
	public const string Version = "2027-01";

	/// <summary>
	/// Who runs Veyra and answers for the personal data, as shown to everyone.
	/// </summary>
	private const string OperatorName = "Gihed Annabi";

	/// <summary>
	/// Where people can ask about their data. Everyone can read it.
	/// </summary>
	private const string ContactAddress = "annabi.gihed@gmail.com";
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the text shown before a consent.
	/// </summary>
	/// <param name="purpose">What the consent is for.</param>
	/// <param name="language">The language of the text.</param>
	/// <returns>The text.</returns>
	public static string For(ConsentPurpose purpose, AppLanguage language) => purpose switch
	{
		ConsentPurpose.HealthData => Pick(
			language,
			"Veyra stores what you enter about your sleep, routines, meals, food, allergies, water, activity, body measurements, conditions, supplements, medicines, health check-ins and the advice of your dietitian, to plan and remind you. These are health-related data. They are stored on a server in the European Union, are not sold and are not used for advertising. You can export them at any time, and you can withdraw this consent in Settings; the features that need it then stop. Withdrawing deletes nothing; to remove all the data, delete your account.",
			"Veyra enregistre ce que vous indiquez sur votre sommeil, vos routines, vos repas, votre alimentation, vos allergies, votre consommation d'eau, votre activité, vos mesures corporelles, vos affections, vos compléments, vos médicaments, vos points santé et les conseils de votre diététicien, afin de planifier et de vous envoyer des rappels. Il s'agit de données liées à la santé. Elles sont stockées sur un serveur dans l'Union européenne, ne sont pas vendues et ne servent pas à la publicité. Vous pouvez les exporter à tout moment et retirer ce consentement dans les paramètres ; les fonctions qui en dépendent s'arrêtent alors. Le retrait ne supprime rien ; pour effacer toutes les données, supprimez votre compte.",
			"Veyra bewaart wat je invult over je slaap, routines, maaltijden, voeding, allergieën, water, beweging, lichaamsmaten, aandoeningen, supplementen, geneesmiddelen, gezondheidscheck-ins en het advies van je diëtist, om te plannen en je te herinneren. Dit zijn gezondheidsgegevens. Ze staan op een server in de Europese Unie, worden niet verkocht en niet voor reclame gebruikt. Je kunt ze altijd exporteren en deze toestemming in de instellingen intrekken; de functies die ze nodig hebben stoppen dan. Intrekken verwijdert niets; verwijder je account om alle gegevens te wissen."),
		ConsentPurpose.HealthConnectImport => Pick(
			language,
			"Veyra reads weight, sleep, activity and step records that you choose in Health Connect and stores a copy in your account. Nothing is written to Health Connect. You can withdraw this consent at any time; no new records are then read. Copies already stored stay until you delete your account.",
			"Veyra lit les données de poids, de sommeil, d'activité et de pas que vous choisissez dans Health Connect et en enregistre une copie dans votre compte. Rien n'est écrit dans Health Connect. Vous pouvez retirer ce consentement à tout moment ; plus aucune donnée n'est alors lue. Les copies déjà enregistrées restent jusqu'à ce que vous supprimiez votre compte.",
			"Veyra leest de gewicht-, slaap-, bewegings- en stappengegevens die je in Health Connect kiest en bewaart een kopie in je account. Er wordt niets naar Health Connect geschreven. Je kunt deze toestemming altijd intrekken; daarna worden geen nieuwe gegevens gelezen. Kopieën die al bewaard zijn, blijven staan tot je je account verwijdert."),
		_ => Pick(
			language,
			"Veyra uses your location to remind you near a shop you chose. For these reminders, your position stays on the phone. You can withdraw this consent at any time.",
			"Veyra utilise votre position pour vous envoyer un rappel près d'un magasin que vous avez choisi. Pour ces rappels, votre position reste sur le téléphone. Vous pouvez retirer ce consentement à tout moment.",
			"Veyra gebruikt je locatie om je te herinneren in de buurt van een winkel die je koos. Voor deze herinneringen blijft je positie op de telefoon. Je kunt deze toestemming altijd intrekken."),
	};

	/// <summary>
	/// Gives the short privacy notice shown before sign-in.
	/// </summary>
	/// <param name="language">The language of the notice.</param>
	/// <returns>The text.</returns>
	public static string PrivacyNotice(AppLanguage language) => Pick(
		language,
		$"You sign in with Google; Veyra receives an identifier for your account, not your password. Features are off until you choose them. Veyra does not give medical advice. Veyra is run by {OperatorName}, {ContactAddress}. Your data stays on a server in the European Union until you delete your account. Backups can hold it for about 30 days more, or longer when no newer backup can be made. When you search for shops near you, your position is rounded to about 1 km, sent to the server and not stored. You can see and export your data in the app. If you cannot correct or delete something there, use the contact address. You can complain to the Belgian Data Protection Authority.",
		$"Vous vous connectez avec Google ; Veyra reçoit un identifiant de votre compte, pas votre mot de passe. Les fonctions restent désactivées tant que vous ne les choisissez pas. Veyra ne donne pas d'avis médical. Veyra est géré par {OperatorName}, {ContactAddress}. Vos données restent sur un serveur dans l'Union européenne jusqu'à ce que vous supprimiez votre compte. Les sauvegardes peuvent les contenir environ 30 jours de plus, ou plus longtemps si aucune sauvegarde plus récente ne peut être faite. Quand vous cherchez des magasins près de vous, votre position est arrondie à environ 1 km, envoyée au serveur et n'est pas enregistrée. Vous pouvez consulter et exporter vos données dans l'application. Si vous ne pouvez pas y corriger ou supprimer un élément, utilisez l'adresse de contact. Vous pouvez introduire une plainte auprès de l'Autorité de protection des données belge.",
		$"Je meldt je aan met Google; Veyra ontvangt een identificatie van je account, niet je wachtwoord. Functies staan uit tot je ze kiest. Veyra geeft geen medisch advies. Veyra wordt beheerd door {OperatorName}, {ContactAddress}. Je gegevens blijven op een server in de Europese Unie tot je je account verwijdert. Back-ups kunnen ze nog ongeveer 30 dagen langer bevatten, of langer als er geen nieuwere back-up kan worden gemaakt. Als je winkels in je buurt zoekt, wordt je positie afgerond op ongeveer 1 km, naar de server gestuurd en niet bewaard. Je kunt je gegevens in de app bekijken en exporteren. Kun je iets daar niet verbeteren of verwijderen, gebruik dan het contactadres. Je kunt een klacht indienen bij de Belgische Gegevensbeschermingsautoriteit.");
	#endregion

	#region Private Helpers
	/// <summary>
	/// Chooses the text of the language.
	/// </summary>
	/// <param name="language">The language wanted.</param>
	/// <param name="english">The text in English.</param>
	/// <param name="french">The text in French.</param>
	/// <param name="dutch">The text in Dutch.</param>
	/// <returns>The text in the language.</returns>
	private static string Pick(AppLanguage language, string english, string french, string dutch) => language switch
	{
		AppLanguage.French => french,
		AppLanguage.Dutch => dutch,
		_ => english,
	};
	#endregion
}
