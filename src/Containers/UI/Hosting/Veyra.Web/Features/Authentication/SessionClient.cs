namespace Veyra.Web.Features.Authentication;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Pivot.Framework.Containers.AspNetCore.ReverseProxy;
using Veyra.ServiceDefaults;
using Veyra.Web.Features.Shared.Api;
using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calls the endpoints of the API that start or end a session or an account. None of these calls is repeated,
///               because the API ends a staff session when a spent token comes back.
/// </summary>
/// <param name="clients">Creates the HTTP client of the session calls.</param>
/// <param name="configuration">Holds the proxy key that lets the API believe the forwarded address.</param>
public sealed class SessionClient(IHttpClientFactory clients, IConfiguration configuration)
{
	#region Constants
	/// <summary>
	/// The name of the HTTP client of the session calls.
	/// </summary>
	public const string ClientName = "veyra-session";

	/// <summary>
	/// The route of the sessions.
	/// </summary>
	private const string Sessions = "api/v1/sessions";

	/// <summary>
	/// The route of the deletions without a session.
	/// </summary>
	private const string AccountDeletions = "api/v1/account-deletions";
	#endregion

	#region Public Methods
	/// <summary>
	/// Asks for the one-time value of a sign-in.
	/// </summary>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The challenge or the failure.</returns>
	public Task<ApiResult<SignInChallenge>> CreateChallengeAsync(IPAddress? visitor, CancellationToken cancellationToken) =>
		PostAsync<SignInChallenge>($"{Sessions}/challenges", body: null, visitor, cancellationToken);

	/// <summary>
	/// Exchanges a Google ID token for an API session.
	/// </summary>
	/// <param name="idToken">The ID token that carries the challenge.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tokens or the failure.</returns>
	public Task<ApiResult<SessionTokens>> CreateAsync(string idToken, IPAddress? visitor, CancellationToken cancellationToken) =>
		PostAsync<SessionTokens>(Sessions, new { idToken }, visitor, cancellationToken);

	/// <summary>
	/// Renews a session.
	/// </summary>
	/// <param name="refreshToken">The unspent refresh token.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new tokens or the failure.</returns>
	public Task<ApiResult<SessionTokens>> RefreshAsync(string refreshToken, IPAddress? visitor, CancellationToken cancellationToken) =>
		PostAsync<SessionTokens>($"{Sessions}/refresh", new { refreshToken }, visitor, cancellationToken);

	/// <summary>
	/// Asks the API whether the session may use the admin endpoints.
	/// </summary>
	/// <param name="accessToken">The access token.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> only when an admin endpoint answered.</returns>
	public async Task<bool> IsStaffAsync(string accessToken, IPAddress? visitor, CancellationToken cancellationToken) =>
		await SendAuthorizedAsync(HttpMethod.Get, "api/v1/admin/audit?pageSize=1", accessToken, visitor, cancellationToken).ConfigureAwait(false) == HttpStatusCode.OK;

	/// <summary>
	/// Ends a session at the API. A lost call leaves a session that expires on its own.
	/// </summary>
	/// <param name="accessToken">The access token.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the API was told.</returns>
	public Task DeleteAsync(string accessToken, IPAddress? visitor, CancellationToken cancellationToken) =>
		SendAuthorizedAsync(HttpMethod.Delete, $"{Sessions}/current", accessToken, visitor, cancellationToken);

	/// <summary>
	/// Asks for the one-time value of a deletion.
	/// </summary>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The challenge or the failure.</returns>
	public Task<ApiResult<SignInChallenge>> CreateDeletionChallengeAsync(IPAddress? visitor, CancellationToken cancellationToken) =>
		PostAsync<SignInChallenge>($"{AccountDeletions}/challenges", body: null, visitor, cancellationToken);

	/// <summary>
	/// Deletes the account of the Google account that the ID token proves.
	/// </summary>
	/// <param name="idToken">The ID token that carries the deletion challenge.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The status, or <see langword="null"/> without an answer.</returns>
	public async Task<HttpStatusCode?> DeleteAccountByIdentityAsync(string idToken, IPAddress? visitor, CancellationToken cancellationToken)
	{
		using var request = new HttpRequestMessage(HttpMethod.Post, AccountDeletions) { Content = JsonContent.Create(new { idToken }, options: ApiJson.Options) };
		return await SendForStatusAsync(request, visitor, cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Posts to an anonymous session endpoint.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="path">The path.</param>
	/// <param name="body">The body, or nothing.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer or the failure.</returns>
	private async Task<ApiResult<T>> PostAsync<T>(string path, object? body, IPAddress? visitor, CancellationToken cancellationToken)
	{
		try
		{
			using var client = clients.CreateClient(ClientName);
			using var content = body is null ? null : JsonContent.Create(body, body.GetType(), options: ApiJson.Options);
			using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = content };
			Forward(request, visitor);
			using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
			if (!response.IsSuccessStatusCode)
			{
				return ApiResult.Failure<T>(await ProblemReader.ReadAsync(response, cancellationToken).ConfigureAwait(false));
			}

			var value = await response.Content.ReadFromJsonAsync<T>(ApiJson.Options, cancellationToken).ConfigureAwait(false);
			return value is null ? ApiResult.Failure<T>(ApiError.Unreachable()) : ApiResult.Success(value);
		}
		catch (Exception exception) when (!cancellationToken.IsCancellationRequested && ApiFailures.IsTransport(exception))
		{
			return ApiResult.Failure<T>(ApiError.Unreachable());
		}
	}

	/// <summary>
	/// Calls an endpoint that needs the access token.
	/// </summary>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path.</param>
	/// <param name="accessToken">The access token.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The status, or <see langword="null"/> without an answer.</returns>
	private async Task<HttpStatusCode?> SendAuthorizedAsync(HttpMethod method, string path, string accessToken, IPAddress? visitor, CancellationToken cancellationToken)
	{
		using var request = new HttpRequestMessage(method, path);
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
		return await SendForStatusAsync(request, visitor, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Sends a call of which only the status matters.
	/// </summary>
	/// <param name="request">The call to the API.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The status, or <see langword="null"/> without an answer.</returns>
	private async Task<HttpStatusCode?> SendForStatusAsync(HttpRequestMessage request, IPAddress? visitor, CancellationToken cancellationToken)
	{
		try
		{
			using var client = clients.CreateClient(ClientName);
			Forward(request, visitor);
			using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
			return response.StatusCode;
		}
		catch (Exception exception) when (!cancellationToken.IsCancellationRequested && ApiFailures.IsTransport(exception))
		{
			return null;
		}
	}

	/// <summary>
	/// Tells the API whom the call is made for, so that its limits count the person and not the web host. Only the address
	/// this host saw is sent, never a header of the request.
	/// </summary>
	/// <param name="request">The call to the API.</param>
	/// <param name="visitor">The address of the person, or nothing.</param>
	private void Forward(HttpRequestMessage request, IPAddress? visitor)
	{
		var section = configuration.GetSection(ReverseProxyTrustOptions.SectionName);
		var key = section[nameof(ReverseProxyTrustOptions.Key)];
		if (visitor is null || string.IsNullOrWhiteSpace(key))
		{
			return;
		}

		var address = visitor.IsIPv4MappedToIPv6 ? visitor.MapToIPv4() : visitor;
		request.Headers.Add(section[nameof(ReverseProxyTrustOptions.KeyHeaderName)] ?? ReverseProxyDefaultsExtensions.KeyHeaderName, key);
		request.Headers.Add("X-Forwarded-For", address.ToString());
	}
	#endregion
}
