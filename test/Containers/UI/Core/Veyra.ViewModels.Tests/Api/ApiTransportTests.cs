namespace Veyra.ViewModels.Tests.Api;

using System.Net;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies how answers from a newer or broken server are read.
/// </summary>
public sealed class ApiTransportTests
{
	#region Tests
	/// <summary>
	/// Verifies that an unknown enum name does not fail the answer.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SendAsync_UnknownEnumName_ReadsTheRest()
	{
		const string Body = """
			{"revision":3,"alarms":[{"stableId":"0193f1c0-0000-7000-8000-000000000001","date":"2026-12-30","wakeLocal":"07:00:00",
			"zoneId":"Europe/Brussels","ringAtUtc":"2026-12-30T06:00:00+00:00","clockChange":"SomethingNew"}]}
			""";

		var result = await ReadScheduleAsync(Body);

		var alarm = Assert.Single(result.Value!.Alarms);
		Assert.False(Enum.IsDefined(alarm.ClockChange));
	}

	/// <summary>
	/// Verifies that an unreadable answer is its own permanent error and not a missing answer.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SendAsync_UnreadableAnswer_IsPermanentError()
	{
		var result = await ReadScheduleAsync("<html></html>");

		Assert.True(result.Error?.IsUnreadable);
		Assert.False(result.Error?.IsTransient);
		Assert.False(result.Error?.IsUnreachable);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the schedule from a server that answers with the body.
	/// </summary>
	/// <param name="body">The JSON the fake server answers.</param>
	/// <returns>The outcome.</returns>
	private static async Task<ApiResult<AlarmSchedule>> ReadScheduleAsync(string body)
	{
		using var handler = new Answer(body);
		using var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.test/") };
		return await new ApiTransport(client).SendAsync(Endpoints.Alarms(), null, default).ConfigureAwait(false);
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Stands in for the server and answers every call with one body.
	/// </summary>
	/// <param name="body">The JSON the handler answers with.</param>
	private sealed class Answer(string body) : HttpMessageHandler
	{
		#region Protected Methods
		/// <inheritdoc />
		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
			Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
		#endregion
	}
	#endregion
}
