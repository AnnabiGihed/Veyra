namespace Veyra.Shared.Tests.Components;

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Microsoft.JSInterop;
using Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks the count-down of the rest between two sets.
/// </summary>
public sealed class RestBarTests : AppContext
{
	#region Fields
	/// <summary>
	/// The clock the bar reads.
	/// </summary>
	private readonly FakeTimeProvider clock = new(new DateTimeOffset(2027, 1, 2, 18, 0, 0, TimeSpan.Zero));
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="RestBarTests"/> class with a clock the tests move.
	/// </summary>
	public RestBarTests()
	{
		Services.AddSingleton<TimeProvider>(clock);
		UseFakes();
	}
	#endregion

	#region Tests
	/// <summary>
	/// The bar counts down and vibrates once when the rest is over.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Render_TimePasses_CountsDownAndVibratesOnce()
	{
		var bar = Render<RestBar>(parameters => parameters.Add(rest => rest.EndsAtUtc, clock.GetUtcNow().AddSeconds(3)));
		Assert.Contains("0:03", bar.Markup, StringComparison.Ordinal);

		clock.Advance(TimeSpan.FromSeconds(1));
		await bar.WaitForAssertionAsync(() => Assert.Contains("0:02", bar.Markup, StringComparison.Ordinal));
		Assert.Empty(JSInterop.Invocations["navigator.vibrate"]);

		clock.Advance(TimeSpan.FromSeconds(5));
		await bar.WaitForAssertionAsync(() => Assert.NotEmpty(bar.FindAll("[role=status]")));
		Assert.Single(JSInterop.Invocations["navigator.vibrate"]);
	}

	/// <summary>
	/// A rest that ended while the screen was closed does not vibrate when the screen opens again.
	/// </summary>
	[Fact]
	public void Render_RestAlreadyOver_DoesNotVibrate()
	{
		var bar = Render<RestBar>(parameters => parameters.Add(rest => rest.EndsAtUtc, clock.GetUtcNow().AddSeconds(-5)));

		clock.Advance(TimeSpan.FromSeconds(2));

		Assert.NotEmpty(bar.FindAll("[role=status]"));
		Assert.Empty(JSInterop.Invocations["navigator.vibrate"]);
	}

	/// <summary>
	/// A phone without vibration still shows that the rest is over.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Render_VibrationUnavailable_StillShowsEnd()
	{
		JSInterop.Setup<bool>("navigator.vibrate", _ => true).SetException(new JSException("No vibration."));
		var bar = Render<RestBar>(parameters => parameters.Add(rest => rest.EndsAtUtc, clock.GetUtcNow().AddSeconds(1)));

		clock.Advance(TimeSpan.FromSeconds(1));

		await bar.WaitForAssertionAsync(() => Assert.NotEmpty(bar.FindAll("[role=status]")));
	}
	#endregion
}
