namespace Veyra.Domain.Features.Supplements;

using Pivot.Framework.Domain.Primitives;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What happened to one planned dose.
/// </summary>
public sealed class SupplementDose : LightweightAggregateRoot<SupplementDoseId>
{
	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // The persistence layer sets it through the constructor or the column.

	/// <summary>
	/// Gets the item.
	/// </summary>
	public SupplementId SupplementId { get; private set; } = null!; // The persistence layer sets it from the column.

	/// <summary>
	/// Gets the date.
	/// </summary>
	public DateOnly Date { get; private set; }

	/// <summary>
	/// Gets the planned time.
	/// </summary>
	public TimeOnly Slot { get; private set; }

	/// <summary>
	/// Gets what happened.
	/// </summary>
	public DoseStatus Status { get; private set; }

	/// <summary>
	/// Gets the instant of recording.
	/// </summary>
	public DateTimeOffset RecordedAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SupplementDose"/> class for the persistence layer.
	/// </summary>
	private SupplementDose()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SupplementDose"/> class.
	/// </summary>
	/// <param name="supplement">The item.</param>
	/// <param name="date">The date.</param>
	/// <param name="slot">The time.</param>
	private SupplementDose(Supplement supplement, DateOnly date, TimeOnly slot)
		: base(SupplementDoseId.New())
	{
		AccountId = supplement.AccountId;
		SupplementId = supplement.Id;
		Date = date;
		Slot = slot;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the record of a dose that still has to be marked.
	/// </summary>
	/// <param name="supplement">The item.</param>
	/// <param name="date">The date.</param>
	/// <param name="slot">The time.</param>
	/// <returns>The record.</returns>
	public static SupplementDose Create(Supplement supplement, DateOnly date, TimeOnly slot)
	{
		ArgumentNullException.ThrowIfNull(supplement);
		return new SupplementDose(supplement, date, slot);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Records what happened.
	/// </summary>
	/// <param name="status">Taken or skipped.</param>
	/// <param name="now">The moment.</param>
	public void Mark(DoseStatus status, DateTimeOffset now)
	{
		Status = status;
		RecordedAtUtc = now;
		Version++;
	}
	#endregion
}
