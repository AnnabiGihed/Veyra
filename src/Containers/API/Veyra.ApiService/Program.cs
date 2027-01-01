namespace Veyra.ApiService;

using Veyra.ApiService.Features.Hosting;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the API host and its development contract viewer.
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
		builder.Configuration.AddVeyraSecretFiles();
		builder.AddVeyraApi();

		var app = builder.Build();
		app.UseVeyraApi();
		app.Run();
	}
	#endregion
}
