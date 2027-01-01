namespace Veyra.Infrastructure.Features.Push;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures push delivery.
/// </summary>
public sealed class PushOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "Push";
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets a value indicating whether hints should be sent. It stays off until the owner chooses a provider library
	/// and credentials.
	/// </summary>
	public bool Enabled { get; set; }
	#endregion
}
