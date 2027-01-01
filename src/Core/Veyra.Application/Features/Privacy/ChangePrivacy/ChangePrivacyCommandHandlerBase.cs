namespace Veyra.Application.Features.Privacy.ChangePrivacy;

using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Loads the privacy settings, applies one change and saves it. Designed for inheritance by the handlers that
///               each apply one kind of change.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="settings">The feature choices and consents.</param>
/// <param name="unitOfWork">Saves the change.</param>
public abstract class ChangePrivacyCommandHandlerBase(IAccountContext context, IPrivacySettingsRepository settings, IUnitOfWork unitOfWork)
{
	#region Protected Methods
	/// <summary>
	/// Applies a change to the settings of the signed-in account.
	/// </summary>
	/// <param name="change">The change; its failure is returned and nothing is saved.</param>
	/// <param name="closer">Closes the open proposals of the features the change stops, or <see langword="null"/> when it stops none.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The new state, or the failure of the change or the save.</returns>
	protected async Task<Result<PrivacyOverview>> ApplyAsync(Func<PrivacySettings, Result> change, ProposalCloser? closer, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(change);
		var current = await settings.FindByIdAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (current is null)
		{
			return Result.Failure<PrivacyOverview>(AccountErrors.NotFound, ResultExceptionType.NotFound);
		}

		var before = ActiveFeatures(current);
		var outcome = change(current);
		if (outcome.IsSuccess)
		{
			if (closer is not null)
			{
				await closer.CloseAsync(context.AccountId, [.. before.Except(ActiveFeatures(current))], cancellationToken).ConfigureAwait(false);
			}

			outcome = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		}

		return outcome.IsFailure
			? Result.Failure<PrivacyOverview>(outcome.Error, outcome.ResultExceptionType)
			: PrivacyOverview.From(current);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Lists the features that may run.
	/// </summary>
	/// <param name="current">The settings.</param>
	/// <returns>The active features.</returns>
	private static List<VeyraFeature> ActiveFeatures(PrivacySettings current) => [.. Enum.GetValues<VeyraFeature>().Where(current.IsActive)];
	#endregion
}
