namespace Veyra.ApiService.Tests.Infrastructure;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Calls the API as one device of one person.
/// </summary>
/// <param name="http">The client of the test host.</param>
/// <param name="google">The stand-in for Google.</param>
internal sealed class ApiClient(HttpClient http, TestGoogleIssuer google) : IDisposable
{
	#region Constants
	/// <summary>
	/// The prefix of every route.
	/// </summary>
	private const string Root = "/api/v1/";
	#endregion

	#region Static Instances
	/// <summary>
	/// The JSON settings of the API.
	/// </summary>
	public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
	#endregion

	#region Properties
	/// <summary>
	/// Gets the tokens of the last sign-in or refresh.
	/// </summary>
	public SessionTokens? Tokens { get; private set; }

	/// <summary>
	/// Gets the Google subject of the last sign-in, to sign the same person in on another host.
	/// </summary>
	public string Subject { get; private set; } = string.Empty;
	#endregion

	#region Public Methods
	/// <summary>
	/// Asks for a challenge and answers it with an ID token.
	/// </summary>
	/// <param name="subject">The person.</param>
	/// <param name="audience">The client that asked for the token.</param>
	/// <returns>The ID token.</returns>
	public async Task<string> CreateIdTokenAsync(string subject, string audience = TestGoogleIssuer.Audience)
	{
		var challenge = await PostAsync<SignInChallenge>("sessions/challenges", body: null).ConfigureAwait(false);
		return google.CreateIdToken(subject, challenge.Nonce, audience);
	}

	/// <summary>
	/// Signs in and uses the access token from then on.
	/// </summary>
	/// <param name="subject">The person.</param>
	/// <param name="audience">The client that asks for the sign-in.</param>
	/// <returns>A task that completes when the client is signed in.</returns>
	public async Task SignInAsync(string subject, string audience = TestGoogleIssuer.Audience)
	{
		var idToken = await CreateIdTokenAsync(subject, audience).ConfigureAwait(false);
		Subject = subject;
		Use(await PostAsync<SessionTokens>("sessions", new { idToken }).ConfigureAwait(false));
	}

	/// <summary>
	/// Uses tokens from now on.
	/// </summary>
	/// <param name="tokens">The tokens.</param>
	public void Use(SessionTokens tokens)
	{
		Tokens = tokens;
		http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
	}

	/// <summary>
	/// Switches features on, with the consents that they need.
	/// </summary>
	/// <param name="features">The names of the features.</param>
	/// <returns>A task that completes when the features are on.</returns>
	public async Task EnableAsync(params string[] features)
	{
		await SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/HealthData", new { textVersion = PrivacySettings.CurrentTextVersion }).ConfigureAwait(false);
		foreach (var feature in features)
		{
			await SendAsync<JsonElement>(HttpMethod.Put, $"privacy/features/{feature}", body: null).ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Sends a request and returns the answer whatever its status.
	/// </summary>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The body, or <see langword="null"/> for none.</param>
	/// <returns>The answer.</returns>
	public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body = null)
	{
		using var request = new HttpRequestMessage(method, Root + path);
		if (body is not null)
		{
			request.Content = JsonContent.Create(body, options: Json);
		}

		return await http.SendAsync(request).ConfigureAwait(false);
	}

	/// <summary>
	/// Sends a request that must succeed and reads its answer.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The body, or <see langword="null"/> for none.</param>
	/// <returns>The answer.</returns>
	public async Task<T> SendAsync<T>(HttpMethod method, string path, object? body)
	{
		using var response = await SendAsync(method, path, body).ConfigureAwait(false);
		var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
		Assert.True(response.StatusCode == HttpStatusCode.OK, $"{method} {path} answered {response.StatusCode} {response.Headers.WwwAuthenticate}: {text}");
		return JsonSerializer.Deserialize<T>(text, Json) ?? throw new InvalidOperationException($"{method} {path} answered nothing.");
	}

	/// <summary>
	/// Sends a request with a body exactly as written and returns the answer whatever its status.
	/// </summary>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path below the version.</param>
	/// <param name="content">The body; this method disposes it.</param>
	/// <returns>The answer.</returns>
	public async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string path, HttpContent content)
	{
		using var request = new HttpRequestMessage(method, Root + path) { Content = content };
		return await http.SendAsync(request).ConfigureAwait(false);
	}

	/// <summary>
	/// Reads a resource that must exist.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="path">The path below the version.</param>
	/// <returns>The answer.</returns>
	public Task<T> GetAsync<T>(string path) => SendAsync<T>(HttpMethod.Get, path, body: null);

	/// <summary>
	/// Posts a request that must succeed.
	/// </summary>
	/// <typeparam name="T">The type of the answer.</typeparam>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The body, or <see langword="null"/> for none.</param>
	/// <returns>The answer.</returns>
	public Task<T> PostAsync<T>(string path, object? body) => SendAsync<T>(HttpMethod.Post, path, body);

	/// <summary>
	/// Checks that a request fails with a status and an error code.
	/// </summary>
	/// <param name="expected">The expected status.</param>
	/// <param name="code">The expected error code, or <see langword="null"/> when the answer carries none.</param>
	/// <param name="method">The HTTP method.</param>
	/// <param name="path">The path below the version.</param>
	/// <param name="body">The body, or <see langword="null"/> for none.</param>
	/// <returns>A task that completes when the answer was checked.</returns>
	public async Task AssertFailsAsync(HttpStatusCode expected, string? code, HttpMethod method, string path, object? body = null)
	{
		using var response = await SendAsync(method, path, body).ConfigureAwait(false);
		var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
		Assert.True(response.StatusCode == expected, $"{method} {path} answered {response.StatusCode} {response.Headers.WwwAuthenticate}: {text}");
		if (code is not null)
		{
			Assert.Equal(code, JsonElement.Parse(text).GetProperty("type").GetString());
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => http.Dispose();
	#endregion
}
