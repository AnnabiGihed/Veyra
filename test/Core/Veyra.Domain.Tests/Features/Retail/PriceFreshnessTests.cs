namespace Veyra.Domain.Tests.Features.Retail;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the freshness boundaries of prices.
/// </summary>
public sealed class PriceFreshnessTests
{
	#region Static Instances
	/// <summary>
	/// The moment of the checks.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);
	#endregion

	#region Tests
	/// <summary>
	/// Each boundary belongs to the older level.
	/// </summary>
	/// <param name="ageInSeconds">The age.</param>
	/// <param name="expected">The level.</param>
	[Theory]
	[InlineData(0, FreshnessLevel.Fresh)]
	[InlineData(86399, FreshnessLevel.Fresh)]
	[InlineData(86400, FreshnessLevel.Recent)]
	[InlineData(259199, FreshnessLevel.Recent)]
	[InlineData(259200, FreshnessLevel.Stale)]
	[InlineData(604799, FreshnessLevel.Stale)]
	[InlineData(604800, FreshnessLevel.Unavailable)]
	public void Of_AgeAtBoundary_GivesTheLevel(int ageInSeconds, FreshnessLevel expected)
	{
		var observed = Now.AddSeconds(-ageInSeconds);

		Assert.Equal(expected, PriceFreshness.Of(observed, null, Now));
	}

	/// <summary>
	/// An explicit confirmation makes an old price current again.
	/// </summary>
	[Fact]
	public void Of_ConfirmedPrice_UsesTheConfirmation()
	{
		Assert.Equal(FreshnessLevel.Fresh, PriceFreshness.Of(Now.AddDays(-30), Now.AddHours(-1), Now));
	}
	#endregion
}
