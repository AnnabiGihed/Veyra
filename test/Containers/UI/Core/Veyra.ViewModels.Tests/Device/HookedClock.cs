namespace Veyra.ViewModels.Tests.Device;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Tells one instant and lets a test act at the moment the code under test asks for it, to force an
///               interleaving.
/// </summary>
/// <param name="now">The instant it tells.</param>
public sealed class HookedClock(DateTimeOffset now) : TimeProvider
{
	#region Properties
	/// <summary>
	/// Gets or sets what happens at the next read of the time; it runs once.
	/// </summary>
	public Action? OnNextRead { get; set; }
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override DateTimeOffset GetUtcNow()
	{
		var hook = OnNextRead;
		OnNextRead = null;
		hook?.Invoke();
		return now;
	}
	#endregion
}
