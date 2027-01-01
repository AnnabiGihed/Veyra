namespace Veyra.Web.Features.Authentication;

using System.Net;
using System.Net.Http.Headers;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Adds the bearer token of the session that a request names, and renews it and sends the request once more
///               when the API refuses it. It holds no state, because the HTTP client factory shares it between staff
///               members.
/// </summary>
/// <param name="tokens">Gives the tokens.</param>
public sealed class StaffTokenHandler(StaffTokenService tokens) : DelegatingHandler
{
	#region Static Instances
	/// <summary>
	/// The request option that names the staff session.
	/// </summary>
	public static readonly HttpRequestOptionsKey<string> SessionOption = new("Veyra.StaffSession");
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	/// <exception cref="SessionRenewalUnavailableException">There is no token because it could not be renewed just now.</exception>
	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(request);
		if (!request.Options.TryGetValue(SessionOption, out var key))
		{
			return Answer(request, HttpStatusCode.Unauthorized);
		}

		var lease = await tokens.GetAccessTokenAsync(key, cancellationToken).ConfigureAwait(false);
		if (lease.AccessToken is not { } accessToken)
		{
			return Ended(request, lease);
		}

		if (request.Content is not null)
		{
			// The body must be readable twice for the second attempt.
			await request.Content.LoadIntoBufferAsync(cancellationToken).ConfigureAwait(false);
		}

		var response = await SendWithAsync(request, accessToken, cancellationToken).ConfigureAwait(false);
		if (response.StatusCode == HttpStatusCode.Unauthorized)
		{
			var renewed = await tokens.RenewAsync(key, accessToken, cancellationToken).ConfigureAwait(false);
			if (renewed.AccessToken is { } next)
			{
				response.Dispose();
				response = await SendWithAsync(request, next, cancellationToken).ConfigureAwait(false);
			}
			else if (!renewed.IsEnded)
			{
				response.Dispose();
				return Ended(request, renewed);
			}
		}

		// The API refuses a signed-in member only when that person is no longer staff.
		if (response.StatusCode == HttpStatusCode.Forbidden)
		{
			await tokens.EndAsync(key, cancellationToken).ConfigureAwait(false);
		}

		return response;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sends the request with a token.
	/// </summary>
	/// <param name="request">The request.</param>
	/// <param name="accessToken">The token.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The answer.</returns>
	private Task<HttpResponseMessage> SendWithAsync(HttpRequestMessage request, string accessToken, CancellationToken cancellationToken)
	{
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
		return base.SendAsync(request, cancellationToken);
	}

	/// <summary>
	/// Answers in place of the API.
	/// </summary>
	/// <param name="request">The request.</param>
	/// <param name="status">The status.</param>
	/// <returns>The answer.</returns>
	private static HttpResponseMessage Answer(HttpRequestMessage request, HttpStatusCode status) => new(status) { RequestMessage = request };

	/// <summary>
	/// Answers a call that has no token. Only an ended sign-in gets an answer: a made-up "unavailable" answer would be
	/// retried by the resilience policy around this handler, which would ask to spend the refresh token again each time.
	/// An exception that the policy does not know passes it at once.
	/// </summary>
	/// <param name="request">The request.</param>
	/// <param name="lease">Why there is no token.</param>
	/// <returns>The unauthorised answer.</returns>
	/// <exception cref="SessionRenewalUnavailableException">The sign-in has not ended.</exception>
	private static HttpResponseMessage Ended(HttpRequestMessage request, AccessTokenLease lease) =>
		lease.IsEnded ? Answer(request, HttpStatusCode.Unauthorized) : throw new SessionRenewalUnavailableException();
	#endregion
}
