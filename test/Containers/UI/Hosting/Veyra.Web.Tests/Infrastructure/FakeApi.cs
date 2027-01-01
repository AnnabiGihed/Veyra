namespace Veyra.Web.Tests.Infrastructure;

using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the API: answers by method and path and records every call.
/// </summary>
internal sealed class FakeApi : HttpMessageHandler, IHttpClientFactory
{
	#region Fields
	/// <summary>
	/// The answers by method and path, newest first.
	/// </summary>
	private readonly ConcurrentStack<(string Route, Func<RecordedCall, Task<HttpResponseMessage>> Answer)> routes = new();

	/// <summary>
	/// The recorded calls in order.
	/// </summary>
	private readonly ConcurrentQueue<RecordedCall> calls = new();
	#endregion

	#region Properties
	/// <summary>
	/// Gets the recorded calls in order.
	/// </summary>
	public IReadOnlyList<RecordedCall> Calls => [.. calls];
	#endregion

	#region Public Methods
	/// <summary>
	/// Answers a route with JSON.
	/// </summary>
	/// <param name="route">The method and the path without query, or with one to match exactly.</param>
	/// <param name="body">The answer.</param>
	/// <param name="status">The status.</param>
	public void Answer(string route, object body, HttpStatusCode status = HttpStatusCode.OK) =>
		routes.Push((route, _ => Task.FromResult(Json(body, status))));

	/// <summary>
	/// Answers a route with a function.
	/// </summary>
	/// <param name="route">The method and the path.</param>
	/// <param name="answer">Builds the answer.</param>
	public void Answer(string route, Func<RecordedCall, Task<HttpResponseMessage>> answer) => routes.Push((route, answer));

	/// <summary>
	/// Builds a JSON answer as the API writes it.
	/// </summary>
	/// <param name="body">The content.</param>
	/// <param name="status">The status.</param>
	/// <returns>The answer.</returns>
	public static HttpResponseMessage Json(object body, HttpStatusCode status = HttpStatusCode.OK) =>
		new(status) { Content = new StringContent(JsonSerializer.Serialize(body, body.GetType(), ApiJson.Options), Encoding.UTF8, "application/json") };

	/// <summary>
	/// Creates a client that reaches this fake.
	/// </summary>
	/// <param name="name">The name of the client.</param>
	/// <returns>The client.</returns>
	public HttpClient CreateClient(string name) => new(this, disposeHandler: false) { BaseAddress = new Uri("https://api.veyra.test/") };
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads a header of a request.
	/// </summary>
	/// <param name="request">The request.</param>
	/// <param name="name">The header.</param>
	/// <returns>The values joined, or nothing.</returns>
	private static string? Header(HttpRequestMessage request, string name) =>
		request.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : null;
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
		var call = new RecordedCall(request.Method.Method, request.RequestUri?.PathAndQuery.TrimStart('/') ?? string.Empty, body, request.Headers.Authorization?.Parameter,
			Header(request, "X-Forwarded-For"), Header(request, "X-Veyra-Proxy-Key"));
		calls.Enqueue(call);
		var exact = $"{call.Method} {call.Path}";
		var path = $"{call.Method} {call.Path.Split('?')[0]}";
		foreach (var (route, answer) in routes)
		{
			if (string.Equals(route, exact, StringComparison.Ordinal) || string.Equals(route, path, StringComparison.Ordinal))
			{
				return await answer(call).ConfigureAwait(false);
			}
		}

		return new HttpResponseMessage(HttpStatusCode.NotFound);
	}
	#endregion
}
