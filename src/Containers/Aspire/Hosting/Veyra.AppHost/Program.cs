namespace Veyra.AppHost;

using Aspire.Hosting;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Composes the server hosts for local development.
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
		var builder = DistributedApplication.CreateBuilder(args);

		var api = builder.AddProject<Projects.Veyra_ApiService>("api")
			.WithHttpHealthCheck(ServiceDefaultsExtensions.HealthPath)
			.WithUrlForEndpoint("http", url =>
			{
				url.Url = "/scalar";
				url.DisplayText = "API reference";
			});
		builder.AddProject<Projects.Veyra_Web>("web")
			.WithReference(api)
			.WithHttpHealthCheck(ServiceDefaultsExtensions.HealthPath);
		builder.AddProject<Projects.Veyra_Jobs>("jobs");

		builder.Build().Run();
	}
	#endregion
}
