namespace Veyra.Domain.Tests.Features.Privacy;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Tests.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies which changes are announced.
/// </summary>
public sealed class PrivacyEventTests
{
	#region Static Instances
	/// <summary>
	/// The moment of the changes.
	/// </summary>
	private static readonly DateTimeOffset Now = new(2027, 1, 4, 8, 0, 0, TimeSpan.Zero);
	#endregion

	#region Event Tests
	/// <summary>
	/// Verifies that switching a feature off is announced once.
	/// </summary>
	[Fact]
	public void DisableFeature_OnlyWhenItWasOn_RaisesEvent()
	{
		var settings = PrivacySettings.Create(AccountId.New());
		settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Now);
		settings.EnableFeature(VeyraFeature.Sleep, Now);

		settings.DisableFeature(VeyraFeature.Sleep, Now);
		settings.DisableFeature(VeyraFeature.Sleep, Now);

		var raised = Assert.IsType<FeatureDisabledDomainEvent>(Assert.Single(settings.GetDomainEvents()));
		Assert.Equal(VeyraFeature.Sleep, raised.Feature);
	}

	/// <summary>
	/// Verifies that withdrawing a standing consent is announced.
	/// </summary>
	[Fact]
	public void WithdrawConsent_Standing_RaisesEvent()
	{
		var settings = PrivacySettings.Create(AccountId.New());
		settings.WithdrawConsent(ConsentPurpose.HealthData, Now);
		Assert.Empty(settings.GetDomainEvents());
		settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Now);

		settings.WithdrawConsent(ConsentPurpose.HealthData, Now);

		Assert.IsType<ConsentWithdrawnDomainEvent>(Assert.Single(settings.GetDomainEvents()));
	}

	/// <summary>
	/// Verifies that a confirmed plan is announced and starts at version zero.
	/// </summary>
	[Fact]
	public void From_Proposal_RaisesEvent()
	{
		var proposal = PlanningExamples.Proposal([PlanningExamples.Plan(PlanningExamples.Monday)], Now);

		var plan = SchedulePlan.From(proposal, null, Now);

		var raised = Assert.IsType<SchedulePlanConfirmedDomainEvent>(Assert.Single(plan.GetDomainEvents()));
		Assert.Equal(plan.Id.Value, raised.PlanId);
		Assert.Equal(0, plan.Version);
	}
	#endregion
}
