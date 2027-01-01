namespace Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A clock that stands still.
/// </summary>
/// <param name="now">The time it shows.</param>
public sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
	#region Public Methods
	/// <inheritdoc />
	public override DateTimeOffset GetUtcNow() => now;
	#endregion
}
