namespace Veyra.ViewModels.Privacy;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the one place of the consent and privacy drafts shown in the app, version 2026-12, pending legal review.
/// </summary>
public static class ConsentTexts
{
	#region Constants
	/// <summary>
	/// The version of these texts; consent is recorded against it and must equal the server's current version.
	/// </summary>
	public const string Version = "2026-12";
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
			"Veyra stores what you enter about your sleep, routines, meals, food, water, activity, body measurements, conditions and supplements, to plan and remind you. These are health-related data. They are stored on a server in the European Union, are not sold and are not used for advertising. You can export or delete them at any time, and you can withdraw this consent in Settings; the features that need it then stop.",
			"Veyra enregistre ce que vous indiquez sur votre sommeil, vos routines, vos repas, votre alimentation, votre consommation d'eau, votre activité, vos mesures corporelles, vos affections et vos compléments, afin de planifier et de vous envoyer des rappels. Il s'agit de données liées à la santé. Elles sont stockées sur un serveur dans l'Union européenne, ne sont pas vendues et ne servent pas à la publicité. Vous pouvez les exporter ou les supprimer à tout moment et retirer ce consentement dans les paramètres ; les fonctions qui en dépendent s'arrêtent alors.",
			"Veyra bewaart wat u invult over uw slaap, routines, maaltijden, voeding, water, beweging, lichaamsmaten, aandoeningen en supplementen, om te plannen en u te herinneren. Dit zijn gezondheidsgegevens. Ze staan op een server in de Europese Unie, worden niet verkocht en niet voor reclame gebruikt. U kunt ze altijd exporteren of verwijderen en deze toestemming in de instellingen intrekken; de functies die ze nodig hebben stoppen dan."),
		ConsentPurpose.HealthConnectImport => Pick(
			language,
			"Veyra reads weight, sleep, activity and step records that you choose in Health Connect and stores a copy in your account. Nothing is written to Health Connect. You can withdraw this consent at any time; no new records are then read.",
			"Veyra lit les données de poids, de sommeil, d'activité et de pas que vous choisissez dans Health Connect et en enregistre une copie dans votre compte. Rien n'est écrit dans Health Connect. Vous pouvez retirer ce consentement à tout moment ; plus aucune donnée n'est alors lue.",
			"Veyra leest de gewicht-, slaap-, bewegings- en stappengegevens die u in Health Connect kiest en bewaart een kopie in uw account. Er wordt niets naar Health Connect geschreven. U kunt deze toestemming altijd intrekken; daarna worden geen nieuwe gegevens gelezen."),
		_ => Pick(
			language,
			"Veyra uses your location to remind you near a shop you chose. Your position stays on the phone. You can withdraw this consent at any time.",
			"Veyra utilise votre position pour vous envoyer un rappel près d'un magasin que vous avez choisi. Votre position reste sur le téléphone. Vous pouvez retirer ce consentement à tout moment.",
			"Veyra gebruikt uw locatie om u te herinneren in de buurt van een winkel die u koos. Uw positie blijft op de telefoon. U kunt deze toestemming altijd intrekken."),
	};

	/// <summary>
	/// Gives the short privacy notice shown before sign-in.
	/// </summary>
	/// <param name="language">The language of the notice.</param>
	/// <returns>The text.</returns>
	public static string PrivacyNotice(AppLanguage language) => Pick(
		language,
		"You sign in with Google; Veyra receives an identifier for your account, not your password. Features are off until you choose them. Veyra does not give medical advice.",
		"Vous vous connectez avec Google ; Veyra reçoit un identifiant de votre compte, pas votre mot de passe. Les fonctions restent désactivées tant que vous ne les choisissez pas. Veyra ne donne pas d'avis médical.",
		"U meldt zich aan met Google; Veyra ontvangt een identificatie van uw account, niet uw wachtwoord. Functies staan uit tot u ze kiest. Veyra geeft geen medisch advies.");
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
