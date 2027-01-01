namespace Veyra.ViewModels.Api;

using Veyra.ViewModels.Demo;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends calls to the server, or to the fictional data while the demo is shown, which never touches the
///               network.
/// </summary>
/// <param name="live">Calls the server.</param>
/// <param name="demo">Answers from fictional data.</param>
/// <param name="sessions">Says which of the two applies.</param>
public sealed class ModeApiClient(IApiClient live, DemoApiClient demo, ISessionManager sessions) : IApiClient
{
	#region IApiClient Implementation
	/// <inheritdoc />
	public Task<ApiResult<T>> SendAsync<T>(ApiRequest<T> request, CancellationToken cancellationToken) =>
		sessions.State == SessionState.Demo ? demo.SendAsync(request, cancellationToken) : live.SendAsync(request, cancellationToken);
	#endregion
}
