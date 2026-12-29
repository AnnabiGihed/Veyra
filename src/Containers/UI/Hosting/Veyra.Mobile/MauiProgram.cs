namespace Veyra.Mobile;

using Radzen;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Composes the MAUI host and makes Blazor Hybrid and Radzen services available to its root component.
/// </summary>
public static class MauiProgram
{
	#region Factory Methods
	/// <summary>
	/// Creates the host used by the Android application entry point.
	/// </summary>
	/// <returns>The MAUI host with services for the local Blazor WebView.</returns>
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder.UseMauiApp<App>();
		builder.Services.AddMauiBlazorWebView();
		builder.Services.AddRadzenComponents();
		return builder.Build();
	}
	#endregion
}
