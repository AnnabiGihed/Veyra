namespace Veyra.ViewModels.Tests.Offline;

using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Tests.Device;
using Veyra.ViewModels.Tests.Fakes;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a check-off made on the phone keeps the amount the person saw when they made it.
/// </summary>
public sealed class OfflineCheckAmountTests : IDisposable
{
	#region Fields
	/// <summary>
	/// The fake server.
	/// </summary>
	private readonly FakeApi api = new();

	/// <summary>
	/// The queue of the phone.
	/// </summary>
	private readonly OfflineOutbox outbox;

	/// <summary>
	/// The screen under test.
	/// </summary>
	private readonly ShoppingViewModel model;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="OfflineCheckAmountTests"/> class.
	/// </summary>
	public OfflineCheckAmountTests()
	{
		var sessions = new FakeSessions();
		var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 29, 8, 0, 0, TimeSpan.Zero));
		outbox = new OfflineOutbox(new MemoryFile(), api, sessions, clock, NullLogger<OfflineOutbox>.Instance);
		model = new ShoppingViewModel(new ScreenServices(api, new RecordingRestore(), sessions, outbox, new FakeLocalizer(), new UtcZone(), clock));
	}
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that an offline tick and an offline price both carry the amount and packs shown, and an untick none.
	/// </summary>
	/// <param name="step">What the person does.</param>
	/// <param name="carriesAmount">Whether the request must say what was bought.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData("tick", true)]
	[InlineData("price", true)]
	[InlineData("untick", false)]
	public async Task CheckAsync_Offline_KeepsTheAmountShown(string step, bool carriesAmount)
	{
		var line = Line();
		api.Failures.Enqueue(ApiError.Unreachable());

		var recorded = string.Equals(step, "price", StringComparison.Ordinal)
			? await model.SetPriceAsync(line, 2, default)
			: await model.CheckAsync(line, string.Equals(step, "tick", StringComparison.Ordinal), default);

		Assert.True(recorded);
		var body = Assert.Single((await outbox.ReadAsync(default)).Actions).Body;
		var quantity = body.GetProperty("quantity");
		var packs = body.GetProperty("packs");
		var ingredient = body.GetProperty("ingredientId");
		var product = body.GetProperty("productId");
		if (carriesAmount)
		{
			Assert.Equal(
				(500m, 2, line.IngredientId, line.ProductId),
				(quantity.GetDecimal(), packs.GetInt32(), ingredient.GetGuid(), product.GetGuid()));
		}
		else
		{
			Assert.Equal(
				(JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null),
				(quantity.ValueKind, packs.ValueKind, ingredient.ValueKind, product.ValueKind));
		}
	}

	/// <summary>
	/// Verifies that a tick the server refuses because the line changed is explained at once, and stays in the queue.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task CheckAsync_LineChanged_SaysWhy()
	{
		api.Failures.Enqueue(new ApiError(409, "Shopping.Line.Changed", "Changed."));

		await model.CheckAsync(Line(), true, default);

		Assert.Equal(("Error.Shopping.Line.Changed", true), (model.Message, model.IsProblem));
		Assert.Equal(OfflineActionState.NeedsAttention, Assert.Single((await outbox.ReadAsync(default)).Actions).State);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives a line of two packs of milk.
	/// </summary>
	/// <returns>The line.</returns>
	private static ShoppingLineView Line() => new(
		Guid.NewGuid(), false, Guid.NewGuid(), "Milk", 500, 0, 500, QuantityUnit.Millilitre, Guid.NewGuid(), "Milk", 250, 2, Aisle.Other, [], false, null);
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => outbox.Dispose();
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Stands for a phone in UTC.
	/// </summary>
	private sealed class UtcZone : IDeviceZone
	{
		#region Properties
		/// <inheritdoc />
		public string TimeZoneId => "UTC";
		#endregion
	}
	#endregion
}
