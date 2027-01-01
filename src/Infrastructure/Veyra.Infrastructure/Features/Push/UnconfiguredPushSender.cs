namespace Veyra.Infrastructure.Features.Push;

using Microsoft.Extensions.Options;
using Veyra.Application.Features.Notifications;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in until a provider is chosen. There is deliberately no Firebase Cloud Messaging client: its
///               credentials and provider library are decisions of the owner. While push is off a hint counts as skipped;
///               switched on without a provider it counts as failed.
/// </summary>
/// <param name="options">The push configuration.</param>
public sealed class UnconfiguredPushSender(IOptions<PushOptions> options) : IPushSender
{
	#region IPushSender Implementation
	/// <inheritdoc />
	public Task<PushOutcome> SendSyncHintAsync(string token, CancellationToken cancellationToken) =>
		Task.FromResult(options.Value.Enabled ? PushOutcome.Failed : PushOutcome.Skipped);
	#endregion
}
