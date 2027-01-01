namespace Veyra.ApiService.Features.Hosting;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures how many requests one caller may send.
/// </summary>
public sealed class RateLimitOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "RateLimits";
	#endregion

	#region Properties
	/// <summary>
	/// Gets the sign-in requests one address may send per minute; a household shares an address. Deletions without a session
	/// have the same number, counted apart.
	/// </summary>
	public int SignInPermits { get; init; } = 30;

	/// <summary>
	/// Gets the exports and deletions one account may request per hour.
	/// </summary>
	public int AccountActionPermits { get; init; } = 10;

	/// <summary>
	/// Gets the requests one account or address may send per minute over the whole API.
	/// </summary>
	public int GeneralPermits { get; init; } = 300;
	#endregion
}
