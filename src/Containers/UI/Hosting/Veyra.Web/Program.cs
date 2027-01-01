namespace Veyra.Web;

using Veyra.ServiceDefaults;
using Veyra.Web.Features.Hosting;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the interactive Radzen admin host.
/// </summary>
public static class Program
{
	#region Public Methods
	/// <summary>
	/// Starts the host with the selected command-line configuration.
	/// </summary>
	/// <param name="args">The command-line arguments passed to the host.</param>
	public static void Main(string[] args)
	{
		var builder = WebApplication.CreateBuilder(args);
		builder.Configuration.AddVeyraSecretFiles();
		var isConfigured = builder.AddVeyraWeb();

		var app = builder.Build();
		app.UseVeyraWeb(isConfigured);
		app.Run();
	}
	#endregion
}
