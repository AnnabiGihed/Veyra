namespace Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The clock of a host under test. It follows the system until a test pins it, so that signing in happens at
///               the real time.
/// </summary>
internal sealed class TestClock : TimeProvider
{
	#region Properties
	/// <summary>
	/// Gets or sets the pinned instant, or <see langword="null"/> for the time of the system.
	/// </summary>
	public DateTimeOffset? Now { get; set; }
	#endregion

	#region Overrides
	/// <inheritdoc />
	public override DateTimeOffset GetUtcNow() => Now ?? base.GetUtcNow();
	#endregion
}
