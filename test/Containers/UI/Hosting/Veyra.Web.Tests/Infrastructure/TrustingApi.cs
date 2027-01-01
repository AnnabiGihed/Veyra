namespace Veyra.Web.Tests.Infrastructure;

using System.Collections.Concurrent;
using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Pivot.Framework.Containers.AspNetCore.ReverseProxy;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the API with the API's own rule for trusting a forwarded address, and records the address it
///               sees.
/// </summary>
internal sealed class TrustingApi : IAsyncDisposable
{
	#region Constants
	/// <summary>
	/// The address the web host calls from.
	/// </summary>
	public const string WebAddress = "10.0.0.5";
	#endregion

	#region Fields
	/// <summary>
	/// The host of the fake.
	/// </summary>
	private readonly WebApplication app;

	/// <summary>
	/// The address each call was counted against, by method and path.
	/// </summary>
	private readonly ConcurrentQueue<(string Route, string? Address)> seen = new();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="TrustingApi"/> class.
	/// </summary>
	/// <param name="answers">Gives the answer of a method and path.</param>
	public TrustingApi(Func<string, HttpContext, Task> answers)
	{
		var builder = WebApplication.CreateBuilder();
		builder.WebHost.UseTestServer();
		builder.Configuration[$"{ReverseProxyTrustOptions.SectionName}:{nameof(ReverseProxyTrustOptions.Key)}"] = WebFactory.ProxyKey;
		builder.AddVeyraReverseProxyTrust();
		app = builder.Build();
		app.Use((context, next) =>
		{
			context.Connection.RemoteIpAddress = IPAddress.Parse(WebAddress);
			return next(context);
		});
		app.UsePivotReverseProxyTrust();
		app.Run(context =>
		{
			var route = $"{context.Request.Method} {context.Request.Path.Value?.TrimStart('/')}";
			seen.Enqueue((route, context.Connection.RemoteIpAddress?.ToString()));
			return answers(route, context);
		});
	}
	#endregion

	#region Properties
	/// <summary>
	/// Gets the calls with the address each was counted against.
	/// </summary>
	public IReadOnlyList<(string Route, string? Address)> Seen => [.. seen];
	#endregion

	#region Public Methods
	/// <summary>
	/// Starts the host.
	/// </summary>
	/// <returns>A task that completes when it listens.</returns>
	public Task StartAsync() => app.StartAsync();

	/// <summary>
	/// Creates the handler that reaches this host.
	/// </summary>
	/// <returns>The handler.</returns>
	public HttpMessageHandler CreateHandler() => app.GetTestServer().CreateHandler();
	#endregion

	#region IAsyncDisposable Implementation
	/// <inheritdoc />
	public ValueTask DisposeAsync() => app.DisposeAsync();
	#endregion
}
