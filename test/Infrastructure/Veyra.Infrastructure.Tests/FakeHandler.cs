namespace Veyra.Infrastructure.Tests;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Answers HTTP requests from memory, so that tests never leave the machine.
/// </summary>
/// <param name="answer">Builds the answer of a request.</param>
internal sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> answer) : HttpMessageHandler
{
	#region Overrides
	/// <inheritdoc />
	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
		Task.FromResult(answer(request));
	#endregion
}
