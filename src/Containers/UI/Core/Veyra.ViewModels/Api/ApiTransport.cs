namespace Veyra.ViewModels.Api;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends calls over HTTP and turns problem details into <see cref="ApiError"/> values.
/// </summary>
/// <param name="client">The client whose base address is the API host.</param>
public sealed class ApiTransport(HttpClient client) : IApiTransport
{
	#region Constants
	/// <summary>
	/// The versioned root of every route.
	/// </summary>
	private const string Root = "api/v1/";
	#endregion

	#region IApiTransport Implementation
	/// <inheritdoc />
	public async Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, string? accessToken, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		using var message = new HttpRequestMessage(request.Method, Root + request.Path);
		if (accessToken is not null)
		{
			message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
		}

		if (request.Body is not null)
		{
			message.Content = JsonContent.Create(request.Body, request.Body.GetType(), options: ApiJson.Options);
		}

		try
		{
			using var response = await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
			return await ReadAsync<T>(response, cancellationToken).ConfigureAwait(false);
		}
		catch (Exception exception) when (!cancellationToken.IsCancellationRequested && IsTransportFailure(exception))
		{
			return ApiResult.Failure<T>(ApiError.Unreachable());
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// A timeout surfaces as a cancellation the caller did not ask for.
	/// </summary>
	/// <param name="exception">What the HTTP client threw.</param>
	/// <returns>Whether the call got no answer, as opposed to a fault in the app.</returns>
	private static bool IsTransportFailure(Exception exception) =>
		exception is HttpRequestException or OperationCanceledException or IOException;

	/// <summary>
	/// Initializes a new instance of the <see cref="Task"/> class.
	/// </summary>
	/// <param name="response">The answer of the server, successful or not.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <typeparam name="T">The value type.</typeparam>
	/// <returns>The deserialised body, or the error the response describes.</returns>
	private static async Task<ApiResult<T>> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
	{
		var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
		if (!response.IsSuccessStatusCode)
		{
			return ApiResult.Failure<T>(ProblemReader.Read(response.StatusCode, text));
		}

		var isEmpty = response.StatusCode == HttpStatusCode.NoContent || string.IsNullOrWhiteSpace(text);
		try
		{
			return ApiResult.Success(isEmpty ? default : JsonSerializer.Deserialize<T>(text, ApiJson.Options));
		}
		catch (Exception exception) when (exception is JsonException or NotSupportedException)
		{
			// The server answered and did what was asked; repeating the call would give the same unreadable answer.
			return ApiResult.Failure<T>(ApiError.Unreadable((int)response.StatusCode));
		}
	}
	#endregion
}
