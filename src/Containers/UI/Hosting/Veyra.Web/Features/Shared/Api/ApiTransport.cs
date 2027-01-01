namespace Veyra.Web.Features.Shared.Api;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends the calls of the signed-in staff member to the API. It names the server-side session on each
///               request; the token itself is added further down the pipeline and never reaches the browser.
/// </summary>
public sealed class ApiTransport : IDisposable
{
	#region Constants
	/// <summary>
	/// The name of the HTTP client that carries the data calls.
	/// </summary>
	public const string ClientName = "veyra-api";

	/// <summary>
	/// The prefix of every route.
	/// </summary>
	private const string Root = "api/v1/";
	#endregion

	#region Fields
	/// <summary>
	/// Creates the HTTP clients.
	/// </summary>
	private readonly IHttpClientFactory clients;

	/// <summary>
	/// Names the signed-in person.
	/// </summary>
	private readonly AuthenticationStateProvider authentication;

	/// <summary>
	/// The latest announced authentication state, or nothing before the first call.
	/// </summary>
	private Task<AuthenticationState>? current;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ApiTransport"/> class.
	/// </summary>
	/// <param name="clients">Creates the HTTP client of the data calls.</param>
	/// <param name="authentication">Names the signed-in person.</param>
	public ApiTransport(IHttpClientFactory clients, AuthenticationStateProvider authentication)
	{
		ArgumentNullException.ThrowIfNull(clients);
		ArgumentNullException.ThrowIfNull(authentication);
		this.clients = clients;
		this.authentication = authentication;
		authentication.AuthenticationStateChanged += OnStateChanged;
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Reads a resource.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="path">The path below the version, with its query.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The resource or the failure.</returns>
	public Task<ApiResult<T>> GetAsync<T>(string path, CancellationToken cancellationToken) =>
		SendAsync<T>(HttpMethod.Get, path, body: null, cancellationToken);

	/// <summary>
	/// Creates a resource or starts an action.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The body, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure.</returns>
	public Task<ApiResult<T>> PostAsync<T>(string path, object? body, CancellationToken cancellationToken) =>
		SendAsync<T>(HttpMethod.Post, path, body, cancellationToken);

	/// <summary>
	/// Changes a resource.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The new content.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure.</returns>
	public Task<ApiResult<T>> PutAsync<T>(string path, object body, CancellationToken cancellationToken) =>
		SendAsync<T>(HttpMethod.Put, path, body, cancellationToken);

	/// <summary>
	/// Starts an action that answers without content.
	/// </summary>
	/// <param name="path">The path below the version.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success or the failure.</returns>
	public Task<ApiResult<bool>> CommandAsync(string path, CancellationToken cancellationToken) =>
		SendAsync<bool>(HttpMethod.Post, path, body: null, cancellationToken);
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => authentication.AuthenticationStateChanged -= OnStateChanged;
	#endregion

	#region Private Helpers
	/// <summary>
	/// Keeps the state that the provider announces, for example after a revalidation.
	/// </summary>
	/// <param name="state">The new state.</param>
	private void OnStateChanged(Task<AuthenticationState> state) => current = state;

	/// <summary>
	/// Sends one request and maps its answer.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The body, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure.</returns>
	private async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
	{
		var state = await (current ??= authentication.GetAuthenticationStateAsync()).ConfigureAwait(false);
		var sessionKey = state.User.FindFirst(StaffClaims.SessionKey)?.Value;
		if (sessionKey is null)
		{
			return ApiResult.Failure<T>(ApiError.SessionEnded());
		}

		using var request = new HttpRequestMessage(method, Root + path);
		request.Options.Set(StaffTokenHandler.SessionOption, sessionKey);
		if (body is not null)
		{
			request.Content = JsonContent.Create(body, body.GetType(), options: ApiJson.Options);
		}

		try
		{
			using var client = clients.CreateClient(ClientName);
			using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
			return await ReadAsync<T>(response, cancellationToken).ConfigureAwait(false);
		}
		catch (SessionRenewalUnavailableException)
		{
			return ApiResult.Failure<T>(ApiError.RenewalUnavailable());
		}
		catch (Exception exception) when (IsTransportFailure(exception, cancellationToken))
		{
			return ApiResult.Failure<T>(ApiError.Unreachable());
		}
	}

	/// <summary>
	/// Tells a lost or unreadable answer from a cancellation by the caller.
	/// </summary>
	/// <param name="exception">The failure.</param>
	/// <param name="cancellationToken">The token of the caller.</param>
	/// <returns><see langword="true"/> for a failure of the call itself.</returns>
	private static bool IsTransportFailure(Exception exception, CancellationToken cancellationToken) =>
		!cancellationToken.IsCancellationRequested && ApiFailures.IsTransport(exception);

	/// <summary>
	/// Maps an answer.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="response">The answer.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure.</returns>
	private static async Task<ApiResult<T>> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		if (response.StatusCode == HttpStatusCode.Unauthorized)
		{
			return ApiResult.Failure<T>(ApiError.SessionEnded());
		}

		if (!response.IsSuccessStatusCode)
		{
			return ApiResult.Failure<T>(await ProblemReader.ReadAsync(response, cancellationToken).ConfigureAwait(false));
		}

		if (response.StatusCode == HttpStatusCode.NoContent)
		{
			// Only commands answer without content, and they ask for a success flag.
			return ApiResult.Success((T)(object)true);
		}

		var value = await response.Content.ReadFromJsonAsync<T>(ApiJson.Options, cancellationToken).ConfigureAwait(false);
		return value is null ? ApiResult.Failure<T>(ApiError.Unreachable()) : ApiResult.Success(value);
	}
	#endregion
}
