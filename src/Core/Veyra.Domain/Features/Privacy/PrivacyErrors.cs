namespace Veyra.Domain.Features.Privacy;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of feature choices and consent.
/// </summary>
public static class PrivacyErrors
{
	#region Static Instances
	/// <summary>
	/// A feature needs a consent that the person has not given.
	/// </summary>
	public static readonly Error ConsentRequired = new("Privacy.Consent.Required", "Give consent for this purpose before you switch the feature on.");

	/// <summary>
	/// The person switched the feature off or never switched it on.
	/// </summary>
	public static readonly Error FeatureDisabled = new("Privacy.Feature.Disabled", "Switch the feature on to use it.");

	/// <summary>
	/// The consent refers to a text that is not the current one.
	/// </summary>
	public static readonly Error ConsentTextOutdated = new("Privacy.Consent.TextOutdated", "Read the current consent text before you accept it.");
	#endregion
}
