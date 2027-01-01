namespace Veyra.Application.Features.Hydration.SaveHydrationSettings;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Hydration;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveHydrationSettingsCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switch.</param>
/// <param name="hydration">The settings.</param>
/// <param name="policyGate">Refuses an own target under an unapproved policy.</param>
/// <param name="unitOfWork">Saves the change.</param>
public sealed class SaveHydrationSettingsCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IHydrationRepository hydration,
	IHealthPolicyGate policyGate,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveHydrationSettingsCommand, HydrationSettingsView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<HydrationSettingsView>> Handle(SaveHydrationSettingsCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Hydration, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<HydrationSettingsView>();
		}

		// Only an own target is checked against health numbers, so only then must the policy be usable.
		var applicable = request.Settings.OverrideTargetMl is null
			? Result.Success(new ApplicablePolicy(HealthPolicy.Draft, false))
			: policyGate.Current();
		if (applicable.IsFailure)
		{
			return applicable.ForwardFailure<HydrationSettingsView>();
		}

		var settings = await hydration.FindSettingsAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		if (request.ExpectedVersion != (settings?.Version ?? 0))
		{
			return Result.Failure<HydrationSettingsView>(HydrationErrors.VersionMismatch, ResultExceptionType.Conflict);
		}

		var target = settings ?? HydrationSettings.Create(context.AccountId);
		var policy = applicable.Value.Policy;
		var updated = target.Update(request.Settings, policy.MinimumOverrideMl, policy.MaximumOverrideMl);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<HydrationSettingsView>();
		}

		if (settings is null)
		{
			hydration.Add(target);
		}

		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return saved.IsFailure ? saved.ForwardFailure<HydrationSettingsView>() : new HydrationSettingsView(target.ToDetails(), target.Version);
	}
	#endregion
}
