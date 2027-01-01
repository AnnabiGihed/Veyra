namespace Veyra.Web.Tests.Features.Hosting;

using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Hosting;
using Veyra.Web.Features.Shared.Api;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that no client of the API follows a redirect or uses a proxy of the machine, which would carry the
///               proxy key or a token to another address.
/// </summary>
public sealed class ApiClientHandlerTests
{
	#region Redirect Tests
	/// <summary>
	/// A redirect of the API is answered as it is, and its target is never called.
	/// </summary>
	/// <param name="name">The client.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(SessionClient.ClientName)]
	[InlineData(ApiTransport.ClientName)]
	public async Task Call_AnsweredWithARedirect_IsNotFollowed(string name)
	{
		var reached = 0;
		var apiBuilder = WebApplication.CreateBuilder();
		apiBuilder.WebHost.UseUrls("http://127.0.0.1:0");
		await using var api = apiBuilder.Build();
		api.MapGet("/moved", () => Results.Redirect("/target"));
		api.MapGet("/target", () => Results.Ok(Interlocked.Increment(ref reached)));
		await api.StartAsync();

		var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
		builder.Configuration["Api:BaseAddress"] = api.Urls.First();
		builder.AddVeyraWeb();
		await using var web = builder.Build();
		var key = web.Services.GetRequiredService<IStaffSessionStore>()
			.Add(new SessionTokens("access", DateTimeOffset.UtcNow.AddMinutes(10), "refresh"), clientAddress: null);
		using var client = web.Services.GetRequiredService<IHttpClientFactory>().CreateClient(name);
		using var request = new HttpRequestMessage(HttpMethod.Get, "moved");
		request.Options.Set(StaffTokenHandler.SessionOption, key);

		using var response = await client.SendAsync(request);

		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		Assert.Equal(0, reached);
	}
	#endregion

	#region Proxy Tests
	/// <summary>
	/// The clients ignore a proxy configured on the machine, which would otherwise see the proxy key and the tokens.
	/// </summary>
	/// <param name="name">The client.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(SessionClient.ClientName)]
	[InlineData(ApiTransport.ClientName)]
	public async Task Handler_OfAnApiClient_UsesNoProxy(string name)
	{
		var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
		builder.AddVeyraWeb();
		await using var web = builder.Build();

		var handler = web.Services.GetRequiredService<IHttpMessageHandlerFactory>().CreateHandler(name);
		while (handler is DelegatingHandler { InnerHandler: { } inner })
		{
			handler = inner;
		}

		Assert.False(Assert.IsType<SocketsHttpHandler>(handler).UseProxy);
	}
	#endregion
}
