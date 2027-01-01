namespace Veyra.Web.Features.Shared.Api;

using System.Text.Json;
using Polly.CircuitBreaker;
using Polly.Timeout;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Recognises the exceptions that mean the API gave no usable answer, including those of the shared resilience
///               policy.
/// </summary>
public static class ApiFailures
{
	#region Public Methods
	/// <summary>
	/// Checks whether an exception comes from the call and not from a fault in this application.
	/// </summary>
	/// <param name="exception">The exception.</param>
	/// <returns><see langword="true"/> for a lost, slow or unreadable answer.</returns>
	public static bool IsTransport(Exception exception) =>
		exception is HttpRequestException or JsonException or TimeoutRejectedException or BrokenCircuitException or OperationCanceledException;
	#endregion
}
