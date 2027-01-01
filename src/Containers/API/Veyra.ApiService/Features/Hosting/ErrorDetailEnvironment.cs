namespace Veyra.ApiService.Features.Hosting;

using Microsoft.Extensions.FileProviders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Tells Pivot's exception middleware which environment it runs in. The middleware writes exception text into
///               answers everywhere except in Production; this type makes every environment but Development count as
///               Production, because that text can hold private values.
/// </summary>
/// <param name="environment">The real environment.</param>
internal sealed class ErrorDetailEnvironment(IHostEnvironment environment) : IHostEnvironment
{
	#region Properties
	/// <inheritdoc />
	public string EnvironmentName { get; set; } = environment.IsDevelopment() ? environment.EnvironmentName : Environments.Production;

	/// <inheritdoc />
	public string ApplicationName { get; set; } = environment.ApplicationName;

	/// <inheritdoc />
	public string ContentRootPath { get; set; } = environment.ContentRootPath;

	/// <inheritdoc />
	public IFileProvider ContentRootFileProvider { get; set; } = environment.ContentRootFileProvider;
	#endregion
}
