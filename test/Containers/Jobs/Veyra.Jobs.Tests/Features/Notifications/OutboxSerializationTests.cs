namespace Veyra.Jobs.Tests.Features.Notifications;

using System.Reflection;
using Newtonsoft.Json;
using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Infrastructure.Messaging.EntityFrameworkCore.MessageBrokers.InProcess;
using Pivot.Framework.Infrastructure.Persistence.EntityFrameworkCore.Outbox.Publisher;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Privacy;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that every domain event survives the outbox, with the serializer settings the framework itself
///               writes and reads with.
/// </summary>
public sealed class OutboxSerializationTests
{
	#region Static Instances
	/// <summary>
	/// An identifier of an account.
	/// </summary>
	private static readonly Guid Account = Guid.CreateVersion7();

	/// <summary>
	/// A moment of an event.
	/// </summary>
	private static readonly DateTime Moment = new(2027, 1, 11, 12, 30, 0, DateTimeKind.Utc);
	#endregion

	#region Properties
	/// <summary>
	/// Gets one event of every kind the domain raises.
	/// </summary>
	public static TheoryData<IDomainEvent> Events => new()
	{
		new MealPlanActivatedDomainEvent(Guid.CreateVersion7(), Moment, Account, Guid.CreateVersion7()),
		new ConsentWithdrawnDomainEvent(Guid.CreateVersion7(), Moment, Account, ConsentPurpose.LocationReminders),
		new FeatureDisabledDomainEvent(Guid.CreateVersion7(), Moment, Account, VeyraFeature.Shopping),
		new SchedulePlanConfirmedDomainEvent(Guid.CreateVersion7(), Moment, Account, Guid.CreateVersion7()),
	};
	#endregion

	#region Round Trip Tests
	/// <summary>
	/// Verifies that an event read back equals the one written.
	/// </summary>
	/// <param name="domainEvent">The event.</param>
	[Theory]
	[MemberData(nameof(Events))]
	public void RoundTrip_OutboxSettings_KeepsEveryValue(IDomainEvent domainEvent)
	{
		var written = SettingsOf(typeof(DomainEventPublisher<VeyraDbContext>), "SerializerSettings");
		var read = SettingsOf(typeof(InProcessMessagePublisher), "DeserializerSettings");

		var restored = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(domainEvent, written), domainEvent.GetType(), read);

		Assert.Equal(domainEvent, restored);
	}

	/// <summary>
	/// Verifies that the theory covers every event of the domain.
	/// </summary>
	[Fact]
	public void Events_Domain_AreAllCovered()
	{
		var declared = typeof(SchedulePlanConfirmedDomainEvent).Assembly.GetTypes()
			.Count(type => !type.IsAbstract && typeof(IDomainEvent).IsAssignableFrom(type));

		Assert.Equal(declared, Events.Count);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the settings a framework class keeps to itself, so that the test fails when the framework changes them.
	/// </summary>
	/// <param name="owner">The framework class.</param>
	/// <param name="name">The field.</param>
	/// <returns>The settings.</returns>
	private static JsonSerializerSettings SettingsOf(Type owner, string name) =>
		(JsonSerializerSettings?)owner.GetField(name, BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null)
			?? throw new InvalidOperationException($"{owner.Name} has no {name}.");
	#endregion
}
