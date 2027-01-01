namespace Veyra.Application.Features.Shopping.Preferences;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="SaveShoppingPreferencesCommand"/>.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="featureGate">The feature switches.</param>
/// <param name="preferences">The choices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveShoppingPreferencesCommandHandler(
	IAccountContext context,
	IFeatureGate featureGate,
	IShoppingPreferencesRepository preferences,
	IUnitOfWork unitOfWork)
	: ICommandHandler<SaveShoppingPreferencesCommand, ShoppingPreferencesView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ShoppingPreferencesView>> Handle(SaveShoppingPreferencesCommand request, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.Shopping, cancellationToken).ConfigureAwait(false);
		if (gate.IsSuccess && request.Details.IsLocationReminderOn)
		{
			gate = await featureGate.EnsureActiveAsync(context.AccountId, VeyraFeature.LocationReminders, cancellationToken).ConfigureAwait(false);
		}

		if (gate.IsFailure)
		{
			return gate.ForwardFailure<ShoppingPreferencesView>();
		}

		var own = await preferences.FindAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		var isNew = own is null;
		own ??= ShoppingPreferences.Create(context.AccountId);
		var updated = own.Update(request.Details, request.ExpectedVersion);
		if (updated.IsFailure)
		{
			return updated.ForwardFailure<ShoppingPreferencesView>();
		}

		if (isNew)
		{
			preferences.Add(own);
		}

		var stored = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		return stored.IsSuccess ? new ShoppingPreferencesView(own.Details, own.Version) : stored.ForwardFailure<ShoppingPreferencesView>();
	}
	#endregion
}
