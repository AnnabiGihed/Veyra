namespace Veyra.Application.Tests.Features.Setup;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Privacy;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Stands in for the feature gate with one feature on.
/// </summary>
/// <param name="active">The feature that is on.</param>
internal sealed class OnlyFeature(VeyraFeature active) : IFeatureGate
{
	#region IFeatureGate Implementation
	/// <inheritdoc />
	public Task<Result> EnsureActiveAsync(AccountId accountId, VeyraFeature feature, CancellationToken cancellationToken) =>
		Task.FromResult(feature == active ? Result.Success() : Result.Failure(new Error("Test.Off", "Off."), ResultExceptionType.AccessDenied));
	#endregion
}
