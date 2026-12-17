namespace Veyra.ApiService;

using Scalar.AspNetCore;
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
		builder.AddServiceDefaults();
		builder.Services.AddOpenApi();

		var app = builder.Build();
		app.MapHealthChecks(ServiceDefaultsExtensions.HealthPath);
		app.MapOpenApi();

		if (app.Environment.IsDevelopment())
		{
			app.MapScalarApiReference();
		}

		app.Run();
	}
	#endregion
}
