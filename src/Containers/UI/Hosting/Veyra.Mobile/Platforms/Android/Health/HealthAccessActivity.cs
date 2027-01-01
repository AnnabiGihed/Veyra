namespace Veyra.Mobile.Health;

using Android.App;
using Android.OS;
using Android.Views;
using Android.Widget;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Localization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Explains the health access where Android asks why the app wants it. It is a native screen, so that it works
///               without the web view; the wording awaits legal approval.
/// </summary>
[Activity(Name = "com.annabigihed.veyra.HealthAccessActivity", Theme = "@android:style/Theme.Material.NoActionBar", Exported = false)]
public sealed class HealthAccessActivity : Activity
{
	#region Constants
	/// <summary>
	/// The size of the title.
	/// </summary>
	private const float TitleSize = 24f;

	/// <summary>
	/// The size of the text.
	/// </summary>
	private const float TextSize = 18f;

	/// <summary>
	/// The space around the content, in pixels.
	/// </summary>
	private const int Space = 48;
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		Draw();

		// Drawn at once, and again when the account's language is known.
		HostServices.Forget(async cancellationToken =>
		{
			await HostServices.Get<DeviceRestore>().ApplyLanguageAsync(cancellationToken).ConfigureAwait(false);
			RunOnUiThread(Draw);
		});
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Shows the explanation.
	/// </summary>
	private void Draw()
	{
		var texts = HealthAccessTexts.For(HostServices.Get<ILocalizer>().Language);
		var layout = new LinearLayout(this) { Orientation = Android.Widget.Orientation.Vertical };
		layout.SetPadding(Space, Space, Space, Space);
		layout.AddView(Line(texts.Title, TitleSize));
		foreach (var paragraph in new[] { texts.Data, texts.When, texts.Where, texts.Withdraw })
		{
			layout.AddView(Line(paragraph, TextSize));
		}

		var close = new Android.Widget.Button(this) { Text = texts.Close };
		close.Click += (_, _) => Finish();
		layout.AddView(close);

		var scroll = new ScrollView(this);
		scroll.SetFitsSystemWindows(true);
		scroll.AddView(layout);
		SetContentView(scroll);
	}

	/// <summary>
	/// Makes one paragraph.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <param name="size">Its size.</param>
	/// <returns>A new, start-aligned text view with space below it that is not yet in the layout.</returns>
	private TextView Line(string text, float size)
	{
		var view = new TextView(this) { Text = text, TextSize = size };
		view.Gravity = GravityFlags.Start;
		view.SetPadding(0, 0, 0, Space);
		return view;
	}
	#endregion
}
