namespace Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one change of a stored quantity. Records are only ever added.
/// </summary>
public sealed class PantryAdjustment
{
	#region Properties
	/// <summary>
	/// Gets the identifier.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the change, positive for more and negative for less.
	/// </summary>
	public decimal Delta { get; private set; }

	/// <summary>
	/// Gets the reason.
	/// </summary>
	public AdjustmentReason Reason { get; private set; }

	/// <summary>
	/// Gets when the change happened.
	/// </summary>
	public DateTimeOffset AtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PantryAdjustment"/> class for persistence.
	/// </summary>
	private PantryAdjustment()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PantryAdjustment"/> class.
	/// </summary>
	/// <param name="delta">The change.</param>
	/// <param name="reason">The reason.</param>
	/// <param name="atUtc">The moment.</param>
	internal PantryAdjustment(decimal delta, AdjustmentReason reason, DateTimeOffset atUtc)
	{
		Id = Guid.CreateVersion7();
		Delta = delta;
		Reason = reason;
		AtUtc = atUtc;
	}
	#endregion
}
