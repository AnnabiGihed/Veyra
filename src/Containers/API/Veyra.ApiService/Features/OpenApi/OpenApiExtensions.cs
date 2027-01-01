namespace Veyra.ApiService.Features.OpenApi;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the API contract beyond what the endpoints declare: its title and the bearer token that private
///               operations need.
/// </summary>
public static class OpenApiExtensions
{
	#region Constants
	/// <summary>
	/// The name of the document, equal to the API version.
	/// </summary>
	public const string DocumentName = "v1";

	/// <summary>
	/// The name of the bearer scheme in the contract.
	/// </summary>
	private const string BearerScheme = "Bearer";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers the contract document.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <returns>The same service collection.</returns>
	public static IServiceCollection AddVeyraOpenApi(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);
		return services.AddOpenApi(DocumentName, options =>
		{
			options.AddDocumentTransformer((document, _, _) =>
			{
				document.Info = new OpenApiInfo { Title = "Veyra API", Version = DocumentName };

				// The address depends on where the document is generated, so the committed contract names none.
				document.Servers = [];
				document.Paths = SortByAddress(document.Paths);
				document.Components ??= new OpenApiComponents();
				document.AddComponent(BearerScheme, new OpenApiSecurityScheme
				{
					Type = SecuritySchemeType.Http,
					Scheme = "bearer",
					BearerFormat = "JWT",
					Description = "The access token from createSession, valid for 15 minutes.",
				});
				return Task.CompletedTask;
			});
			options.AddOperationTransformer(RequireBearerAsync);
		});
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sorts the paths by character code. The framework sorts them by the culture of the machine, which would make the
	/// committed contract differ between machines.
	/// </summary>
	/// <param name="paths">The paths in the order of the framework.</param>
	/// <returns>The same paths, sorted.</returns>
	private static OpenApiPaths SortByAddress(OpenApiPaths paths)
	{
		var sorted = new OpenApiPaths();
		foreach (var (address, item) in paths.OrderBy(path => path.Key, StringComparer.Ordinal))
		{
			sorted.Add(address, item);
		}

		return sorted;
	}

	/// <summary>
	/// Marks an operation as private unless it allows anonymous access.
	/// </summary>
	/// <param name="operation">The operation.</param>
	/// <param name="context">The endpoint the operation describes.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A completed task.</returns>
	private static Task RequireBearerAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
	{
		if (!context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
		{
			operation.Security = [new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(BearerScheme, context.Document)] = [] }];
		}

		return Task.CompletedTask;
	}
	#endregion
}
