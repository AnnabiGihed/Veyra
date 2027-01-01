namespace Veyra.Jobs;

using Veyra.Jobs.Features.Hosting;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Starts the worker host for scheduled work.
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
		var builder = Host.CreateApplicationBuilder(args);
		builder.Configuration.AddVeyraSecretFiles();
		builder.AddVeyraJobs();

		using var host = builder.Build();
		host.Run();
	}
	#endregion
}
