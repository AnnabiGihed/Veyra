namespace Veyra.Application.Features.Notifications;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores push devices and the attempts to reach them. Every read of devices is limited to one account, except the one that
///               takes a token away from whoever held it before.
/// </summary>
public interface IPushDeviceRepository
{
	#region Methods
	/// <summary>
	/// Lists the devices of an account, ready to be changed.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The devices.</returns>
	Task<IReadOnlyList<PushDevice>> ListAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the devices of any account that hold a token, ready to be removed.
	/// </summary>
	/// <param name="token">The token the caller presented.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The devices; never to be shown to the caller.</returns>
	Task<IReadOnlyList<PushDevice>> ListByTokenAsync(string token, CancellationToken cancellationToken);

	/// <summary>
	/// Checks whether an attempt was recorded before.
	/// </summary>
	/// <param name="attemptId">The identifier of the attempt.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>True when it was.</returns>
	Task<bool> HasAttemptAsync(Guid attemptId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a device.
	/// </summary>
	/// <param name="device">The device.</param>
	void Add(PushDevice device);

	/// <summary>
	/// Stages an attempt.
	/// </summary>
	/// <param name="attempt">The attempt.</param>
	void Add(PushAttempt attempt);

	/// <summary>
	/// Stages the removal of a device with its attempts.
	/// </summary>
	/// <param name="device">The device.</param>
	void Remove(PushDevice device);
	#endregion
}
