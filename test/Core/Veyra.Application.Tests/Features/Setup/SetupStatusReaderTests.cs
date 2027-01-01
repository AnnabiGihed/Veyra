namespace Veyra.Application.Tests.Features.Setup;

using Veyra.Application.Features.Setup;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that the setup does not look at data the person gave no consent for.
/// </summary>
public sealed class SetupStatusReaderTests
{
	#region Tests
	/// <summary>
	/// Verifies that no sleep, body, meal or shopping data is read while only water is on.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task ListMissing_FeaturesOff_ReadsNoneOfTheirData()
	{
		var stores = new NoReads();
		var body = default(BodySetupReader)!; // A call to it would fail the test, which is the point.
		var reader = new SetupStatusReader(new OnlyFeature(VeyraFeature.Hydration), stores, stores, body, stores, stores);

		Assert.Empty(await reader.ListMissingAsync(AccountId.New(), CancellationToken.None));
	}
	#endregion
}
