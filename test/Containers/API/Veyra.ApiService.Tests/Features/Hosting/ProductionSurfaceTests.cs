namespace Veyra.ApiService.Tests.Features.Hosting;

using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pivot.Framework.Domain.Shared;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what a published API shows to a caller who has not signed in, and which settings stop it from
///               starting.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class ProductionSurfaceTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The text of a failure that no answer may repeat.
	/// </summary>
	private const string HiddenDetail = "private-detail-that-must-not-leave";
	#endregion

	#region Tests
	/// <summary>
	/// Verifies the exact set of endpoints that answer without a session.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Endpoints_Production_OnlyTheListedOnesAreAnonymous()
	{
		await using var api = ProductionHost.Create(await server.CreateEmptyDatabaseAsync());
		using var client = api.CreateClient();

		var anonymous = api.Services.GetRequiredService<EndpointDataSource>().Endpoints
			.OfType<RouteEndpoint>()
			.Where(endpoint => endpoint.Metadata.GetMetadata<IAllowAnonymous>() is not null)
			.Select(endpoint => $"{Methods(endpoint)} /{endpoint.RoutePattern.RawText?.TrimStart('/')}")
			.Order(StringComparer.Ordinal);

		Assert.Equal(
			[
				"* /health/live",
				"* /health/ready",
				"* /{*path}",
				"POST /api/v{version:apiVersion}/account-deletions",
				"POST /api/v{version:apiVersion}/account-deletions/challenges",
				"POST /api/v{version:apiVersion}/sessions",
				"POST /api/v{version:apiVersion}/sessions/challenges",
				"POST /api/v{version:apiVersion}/sessions/refresh",
			],
			anonymous,
			StringComparer.Ordinal);
	}

	/// <summary>
	/// Verifies that a path without an endpoint is not found and a protected one asks for a session.
	/// </summary>
	/// <param name="path">The path.</param>
	/// <param name="expected">The status.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("/does-not-exist", HttpStatusCode.NotFound)]
	[InlineData("/api/v1/does-not-exist", HttpStatusCode.NotFound)]
	[InlineData("/favicon.ico", HttpStatusCode.NotFound)]
	[InlineData("/.env", HttpStatusCode.NotFound)]
	[InlineData("/appsettings.json", HttpStatusCode.NotFound)]
	[InlineData("/api/v1/account", HttpStatusCode.Unauthorized)]
	[InlineData("/api/v1/admin/audit", HttpStatusCode.Unauthorized)]
	public async Task Get_AnonymousInProduction_Answers(string path, HttpStatusCode expected)
	{
		await using var api = ProductionHost.Create(await server.CreateEmptyDatabaseAsync());
		using var client = api.CreateClient();

		using var response = await client.GetAsync(new Uri(path, UriKind.Relative));

		Assert.Equal(expected, response.StatusCode);
	}

	/// <summary>
	/// Verifies that unreviewed health rules cannot be switched on in a published host.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Start_ProductionWithUnreviewedRules_Fails()
	{
		var settings = ProductionHost.Settings();
		settings["HealthPolicy:AllowUnreviewed"] = "true";
		await using var api = ProductionHost.Create(await server.CreateEmptyDatabaseAsync(), settings);

		var error = Assert.ThrowsAny<Exception>(() => api.CreateClient());

		Assert.Contains("HealthPolicy:AllowUnreviewed", error.ToString(), StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that a failure on a test system gives no detail of the exception.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Request_FailingInStaging_HidesTheException()
	{
		await using var api = new ApiFactory(await server.CreateEmptyDatabaseAsync(), ProductionHost.Settings(), environment: "Staging");
		await using var failing = api.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
		{
			services.RemoveAll<IGoogleSignInVerifier>();
			services.AddSingleton<IGoogleSignInVerifier>(new FailingVerifier());
		}));
		using var client = failing.CreateClient();

		using var response = await client.PostAsync(new Uri("/api/v1/sessions/challenges", UriKind.Relative), content: null);
		var text = await response.Content.ReadAsStringAsync();

		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.DoesNotContain(HiddenDetail, text, StringComparison.Ordinal);
		Assert.DoesNotContain(nameof(FailingVerifier), text, StringComparison.Ordinal);
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Names the methods of an endpoint.
	/// </summary>
	/// <param name="endpoint">The endpoint.</param>
	/// <returns>The methods, or an asterisk for any.</returns>
	private static string Methods(RouteEndpoint endpoint) =>
		endpoint.Metadata.GetMetadata<HttpMethodMetadata>() is { } methods ? string.Join(',', methods.HttpMethods.Order(StringComparer.Ordinal)) : "*";
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Stands in for a part of the host that fails with a private message.
	/// </summary>
	private sealed class FailingVerifier : IGoogleSignInVerifier
	{
		#region IGoogleSignInVerifier Implementation
		/// <inheritdoc />
		public Task<Result<SignInChallenge>> CreateChallengeAsync(ChallengePurpose purpose, CancellationToken cancellationToken) => throw new InvalidOperationException(HiddenDetail);

		/// <inheritdoc />
		public Task<Result<VerifiedIdentity>> VerifyAsync(string idToken, ChallengePurpose purpose, CancellationToken cancellationToken) =>
			throw new InvalidOperationException(HiddenDetail);
		#endregion
	}
	#endregion
}
