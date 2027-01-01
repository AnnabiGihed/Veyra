namespace Veyra.Shared.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is a clock that stands at noon on 29 December 2026, so that dates a screen derives from today do not
///              change with the day the tests run. Timers still run in real time.
/// </summary>
public sealed class FixedDay : TimeProvider
{
	#region Public Methods
	/// <inheritdoc />
	public override DateTimeOffset GetUtcNow() => new(2026, 12, 29, 12, 0, 0, TimeSpan.Zero);
	#endregion
}
