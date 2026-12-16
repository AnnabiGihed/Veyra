namespace Veyra.Mobile;

using Microsoft.AspNetCore.Components.WebView.Maui;
using Veyra.Mobile.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Provides the native window that hosts the local Blazor app.
/// </summary>
public sealed class App : Microsoft.Maui.Controls.Application
{
	#region Overrides
	/// <inheritdoc />
	protected override Window CreateWindow(IActivationState? activationState)
	{
		var webView = new BlazorWebView
		{
			HostPage = "wwwroot/index.html",
			RootComponents =
			{
				new RootComponent { Selector = "#app", ComponentType = typeof(Root) },
			},
		};

		return new Window(new ContentPage { Content = webView });
	}
	#endregion
}
