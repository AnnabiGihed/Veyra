namespace Veyra.ViewModels.Device;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains the access to Health Connect where Android asks for it, outside the app's screens. The wording
///               awaits legal approval.
/// </summary>
/// <param name="Title">The title.</param>
/// <param name="Data">Which data are read.</param>
/// <param name="When">When they are read.</param>
/// <param name="Where">Where they go.</param>
/// <param name="Withdraw">How the access and the consent are withdrawn.</param>
/// <param name="Close">The button that closes the explanation.</param>
public sealed record HealthAccessTexts(string Title, string Data, string When, string Where, string Withdraw, string Close)
{
	#region Properties
	/// <summary>
	/// Gets the English words.
	/// </summary>
	private static HealthAccessTexts English { get; } = new(
		"Why Veyra asks for health data",
		"Veyra asks to read four kinds of data from Health Connect: weight, sleep, exercise and steps. It writes nothing to Health Connect.",
		"Veyra reads them only when you start an import in the app.",
		"What is imported is sent to your Veyra account and stored there.",
		"You can take back the access at any time in the Health Connect settings of your phone, and withdraw your consent under Consents in the settings of Veyra. After that nothing new is read.",
		"Close");

	/// <summary>
	/// Gets the French words.
	/// </summary>
	private static HealthAccessTexts French { get; } = new(
		"Pourquoi Veyra demande des données de santé",
		"Veyra demande à lire quatre types de données dans Health Connect : le poids, le sommeil, l'activité physique et les pas. Rien n'est écrit dans Health Connect.",
		"Veyra les lit uniquement lorsque vous lancez une importation dans l'application.",
		"Les données importées sont envoyées à votre compte Veyra et y sont enregistrées.",
		"Vous pouvez retirer l'accès à tout moment dans les paramètres Health Connect de votre téléphone, et retirer votre consentement sous Consentements dans les paramètres de Veyra. Ensuite, plus rien de nouveau n'est lu.",
		"Fermer");

	/// <summary>
	/// Gets the Dutch words.
	/// </summary>
	private static HealthAccessTexts Dutch { get; } = new(
		"Waarom Veyra om gezondheidsgegevens vraagt",
		"Veyra vraagt om vier soorten gegevens uit Health Connect te lezen: gewicht, slaap, beweging en stappen. Er wordt niets naar Health Connect geschreven.",
		"Veyra leest ze alleen wanneer je in de app een import start.",
		"Wat wordt geïmporteerd, gaat naar je Veyra-account en wordt daar bewaard.",
		"Je kunt de toegang altijd intrekken in de Health Connect-instellingen van je telefoon, en je toestemming intrekken onder Toestemmingen in de instellingen van Veyra. Daarna wordt niets nieuws meer gelezen.",
		"Sluiten");
	#endregion

	#region Public Methods
	/// <summary>
	/// Picks the words of a language.
	/// </summary>
	/// <param name="language">The language.</param>
	/// <returns>The words.</returns>
	public static HealthAccessTexts For(AppLanguage language) => language switch
	{
		AppLanguage.French => French,
		AppLanguage.Dutch => Dutch,
		_ => English,
	};
	#endregion
}
