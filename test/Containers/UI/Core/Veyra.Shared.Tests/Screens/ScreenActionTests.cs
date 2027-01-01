namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks what the screens send when someone acts on them.
/// </summary>
public sealed class ScreenActionTests : AppContext
{
	#region Tests
	/// <summary>
	/// A quick entry without a connection stays on the phone and is shown as pending.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FoodLog_QuickEntryOffline_ShowsPending()
	{
		UseFakes();
		var screen = Render<FoodLog>();
		var name = await screen.WaitForElementAsync("input.vy-quick-name");
		Api.Failure = ApiError.Unreachable();

		await name.ChangeAsync("Soup");
		await screen.Find("input.vy-quick-kcal").ChangeAsync("250");
		await screen.Find("button.vy-quick-add").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("Soup", screen.Markup, StringComparison.Ordinal));
		Assert.Contains("Pending", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Digits of a barcode look the product up by its barcode.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FoodLog_DigitsSearched_AsksByBarcode()
	{
		UseFakes();
		Api.Answers[typeof(DaySummaryView)] = new DaySummaryView(new DateOnly(2026, 12, 29), [], new Nutrients(0, 0, 0, 0, 0, 0, 0, 0), null, null, null, null, [], false);
		var screen = Render<FoodLog>();
		var term = await screen.WaitForElementAsync("input[type=search]");

		await term.ChangeAsync("5400000000001");
		await screen.Find("button.vy-search").ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("GET tracking/foods/barcodes/5400000000001", Api.Calls, StringComparer.Ordinal));
	}

	/// <summary>
	/// Records are imported only on a phone that has Health Connect, after access is granted.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Settings_HealthConnectImport_SendsRecords()
	{
		UseFakes();
		Phone.Health = HealthConnectAvailability.Ready;
		Phone.IsHealthGranted = true;
		Api.Answers[typeof(ImportTally)] = new ImportTally(3, 0, 0);
		var screen = Render<Settings>();
		var button = await screen.WaitForElementAsync("button.vy-import");

		await button.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("3 new records", screen.Markup, StringComparison.Ordinal));
		Assert.Contains("POST health-connect/imports", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// A failed read is called a failure, not an empty result, and nothing is sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Settings_HealthConnectUnreadable_SaysSoAndSendsNothing()
	{
		UseFakes();
		Phone.Health = HealthConnectAvailability.Ready;
		Phone.IsHealthGranted = true;
		Phone.IsHealthUnreadable = true;
		var screen = Render<Settings>();
		var button = await screen.WaitForElementAsync("button.vy-import");

		await button.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("could not be read", screen.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain("POST health-connect/imports", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// A new language is kept on the phone before the words change, because what redraws on that change reads it there.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Settings_NewLanguage_IsKeptBeforeTheWordsChange()
	{
		UseFakes();
		Api.Answers[typeof(AccountProfile)] = new AccountProfile(Sessions.AccountId!.Value, AppLanguage.French, "Europe/Brussels", DateTimeOffset.UnixEpoch, 2);
		var cache = Services.GetRequiredService<IReadCache>();
		var words = Services.GetRequiredService<ILocalizer>();
		Task<AccountProfile?>? kept = null;
		words.Changed += (_, _) => kept = cache.ReadAsync<AccountProfile>(Endpoints.Account().Path, default);
		var model = Services.GetRequiredService<SettingsViewModel>();

		await model.SavePreferencesAsync(default);

		Assert.NotNull(kept);
		Assert.Equal(AppLanguage.French, (await kept)?.Language);
	}

	/// <summary>
	/// A storage failure at start shows a message with a retry, and the person stays signed in.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task App_StorageFailsAtStart_OffersRetryAndKeepsTheSession()
	{
		UseFakes();
		Sessions.FailingRestores = 1;
		var app = Render<VeyraApp>();
		var retry = await app.WaitForElementAsync("button.vy-storage-retry");
		Assert.Contains("You are not signed out", app.Markup, StringComparison.Ordinal);

		await retry.ClickAsync(new MouseEventArgs());

		await app.WaitForAssertionAsync(() => Assert.Empty(app.FindAll("div.vy-storage")));
		Assert.False(Sessions.HasSignedOut);
		Assert.Equal(SessionState.SignedIn, Sessions.State);
	}

	/// <summary>
	/// A session file that Android refuses to open shows the same message with a retry, not an empty screen.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task App_StorageAccessRefusedAtStart_OffersRetry()
	{
		UseFakes();
		Sessions.FailingRestores = 1;
		Sessions.RestoreFailure = new UnauthorizedAccessException("The fake storage refuses access.");
		var app = Render<VeyraApp>();

		var retry = await app.WaitForElementAsync("button.vy-storage-retry");
		await retry.ClickAsync(new MouseEventArgs());

		await app.WaitForAssertionAsync(() => Assert.Empty(app.FindAll("div.vy-storage")));
	}

	/// <summary>
	/// A reset is only run after its confirmation, and the app starts afterwards.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task App_StorageStaysUnreadable_ResetsOnlyAfterConfirmation()
	{
		var reset = new FakeReset { FailingCalls = 1 };
		Services.AddSingleton<IDeviceReset>(reset);
		UseFakes();
		Sessions.FailingRestores = 1;
		var app = Render<VeyraApp>();
		var ask = await app.WaitForElementAsync("button.vy-reset");

		await ask.ClickAsync(new MouseEventArgs());
		Assert.Equal(0, reset.Calls);
		await app.Find("button.vy-reset-confirm").ClickAsync(new MouseEventArgs());

		await app.WaitForElementAsync("p.vy-reset-failed");
		await app.Find("button.vy-reset").ClickAsync(new MouseEventArgs());
		await app.Find("button.vy-reset-confirm").ClickAsync(new MouseEventArgs());
		await app.WaitForAssertionAsync(() => Assert.Empty(app.FindAll("div.vy-storage")));
		Assert.Equal(2, reset.Calls);
	}

	/// <summary>
	/// A host without a reset offers none.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task App_NoResetOnTheHost_OffersNone()
	{
		UseFakes();
		Sessions.FailingRestores = 1;
		var app = Render<VeyraApp>();

		await app.WaitForElementAsync("button.vy-storage-retry");

		Assert.Empty(app.FindAll("button.vy-reset"));
	}

	/// <summary>
	/// A phone without Health Connect offers no import.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Settings_NoHealthConnect_OffersNoImport()
	{
		UseFakes();
		var screen = Render<Settings>();

		await screen.WaitForElementAsync("button.vy-export");

		Assert.Empty(screen.FindAll("button.vy-import"));
	}

	/// <summary>
	/// A new supplement is sent to the server.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Supplements_Add_SendsSupplement()
	{
		UseFakes();
		Api.Answers[typeof(IReadOnlyList<SupplementView>)] = Array.Empty<SupplementView>();
		var screen = Render<Supplements>();
		await screen.WaitForElementAsync("button.vy-add");

		await screen.Find("input[maxlength='100']").ChangeAsync("Vitamin D");
		await screen.InvokeAsync(() => screen.Find("input[type=time]").ChangeAsync("08:00:00"));
		await screen.InvokeAsync(() => screen.Find("button.vy-add").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains("POST supplements", Api.Calls, StringComparer.Ordinal));
	}
	#endregion
}
