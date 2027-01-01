namespace Veyra.Shared.Tests;

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Privacy;
using Veyra.ViewModels.Reminders;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Renders the screens with the real registrations, fake Android adapters and a fake server.
/// </summary>
public abstract class AppContext : BunitContext
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="AppContext"/> class.
	/// </summary>
	protected AppContext()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		Folder = Directory.CreateTempSubdirectory("veyra-ui").FullName;
		Services.AddVeyraApp(new Uri("https://veyra.invalid/"), Folder);
		Services.AddSingleton<TimeProvider>(new FixedDay());
		Services.AddSingleton<IContentProtector>(Phone);
		Services.AddSingleton<IGoogleSignInProvider>(Phone);
		Services.AddSingleton<IAlarmScheduler>(Phone);
		Services.AddSingleton<IReminderScheduler>(Phone);
		Services.AddSingleton<IDevicePermissions>(Phone);
		Services.AddSingleton<IDeviceZone>(Phone);
		Services.AddSingleton<IDeviceLocation>(Phone);
		Services.AddSingleton<IConnectivity>(Phone);
		Services.AddSingleton<IExportSaver>(Phone);
		Services.AddSingleton<IPushRegistration>(Phone);
		Services.AddSingleton<IHealthConnectReader>(Phone);
	}
	#endregion

	#region Properties
	/// <summary>
	/// Gets the answer of a server on which the person agreed to an earlier text than the one in the app.
	/// </summary>
	protected static PrivacyOverview ConsentForEarlierText { get; } = EarlierConsent(ConsentTexts.Version);

	/// <summary>
	/// Gets the answer of a server that asks for a text this app does not have yet.
	/// </summary>
	protected static PrivacyOverview ConsentForTextOfNewerApp { get; } = EarlierConsent("2099-01");

	/// <summary>
	/// Gets the fake server.
	/// </summary>
	protected FakeApi Api { get; } = new();

	/// <summary>
	/// Gets the fake phone.
	/// </summary>
	protected FakePhone Phone { get; } = new();

	/// <summary>
	/// Gets the fake session.
	/// </summary>
	protected FakeSessions Sessions { get; } = new();

	/// <summary>
	/// Gets the folder of the encrypted files.
	/// </summary>
	protected string Folder { get; }
	#endregion

	#region Protected Methods
	/// <summary>
	/// Replaces the server and the session with the fakes and words the app in English.
	/// </summary>
	protected void UseFakes()
	{
		Services.AddSingleton<IApiClient>(Api);
		Services.AddSingleton<ISessionManager>(Sessions);
		Services.GetRequiredService<ILocalizer>().Use(AppLanguage.English);

		// The session tells the stores whose data they hold; the fake session does not, so the tests do.
		foreach (var data in Services.GetServices<ISessionBoundData>())
		{
			data.Bind(Sessions.AccountId);
		}
	}

	/// <inheritdoc />
	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing && Directory.Exists(Folder))
		{
			RemoveFolder();
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the answer for a person whose consent stands for an earlier text.
	/// </summary>
	/// <param name="currentVersion">The text version the server asks for.</param>
	/// <returns>The answer.</returns>
	private static PrivacyOverview EarlierConsent(string currentVersion) =>
		new([], [new ConsentState(ConsentPurpose.HealthData, true, new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero), currentVersion, true)], 1);

	/// <summary>
	/// Removes the test folder; a screen may still be writing its saved copy, which the system then cleans up later.
	/// </summary>
	private void RemoveFolder()
	{
		try
		{
			Directory.Delete(Folder, recursive: true);
		}
		catch (IOException)
		{
			// The folder is in the temporary directory and holds only fake data.
		}
	}
	#endregion
}
