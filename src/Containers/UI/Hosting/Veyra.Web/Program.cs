namespace Veyra.Web;

using Radzen;
using Veyra.ServiceDefaults;
using Veyra.Web.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the interactive Radzen admin host.
/// </summary>
internal static class Program
{
	#region Public Methods
	/// <summary>
	/// Starts the host with the selected command-line configuration.
	/// </summary>
	/// <param name="args">The command-line arguments passed to the host.</param>
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);
		builder.AddServiceDefaults();
		builder.Services.AddRazorComponents().AddInteractiveServerComponents();
		builder.Services.AddRadzenComponents();

		var app = builder.Build();
		app.UseAntiforgery();
		app.MapStaticAssets();
		app.MapHealthChecks(ServiceDefaultsExtensions.HealthPath);
		app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
		app.Run();
	}
	#endregion
}
