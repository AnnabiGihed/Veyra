namespace Veyra.ApiService.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures which Google clients may sign in and who is staff.
/// </summary>
public sealed class GoogleOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "Google";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the address of Google's OpenID Connect metadata.
	/// </summary>
	public Uri MetadataAddress { get; init; } = new("https://accounts.google.com/.well-known/openid-configuration");

	/// <summary>
	/// Gets the client identifiers of the phone app.
	/// </summary>
	public IReadOnlyList<string> ClientIds { get; init; } = [];

	/// <summary>
	/// Gets the client identifiers of the admin web app.
	/// </summary>
	public IReadOnlyList<string> StaffClientIds { get; init; } = [];

	/// <summary>
	/// Gets the Google subjects that may start a staff session.
	/// </summary>
	public IReadOnlyList<string> StaffSubjects { get; init; } = [];
	#endregion
}
