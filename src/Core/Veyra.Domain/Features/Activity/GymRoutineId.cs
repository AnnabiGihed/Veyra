namespace Veyra.Domain.Features.Activity;

using Pivot.Framework.Domain.Primitives;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Identifies a saved gym routine.
/// </summary>
/// <param name="Value">The underlying identifier; never empty.</param>
public sealed record GymRoutineId(Guid Value) : StronglyTypedGuidId<GymRoutineId>(Value)
{
	#region Factory Methods
	/// <summary>
	/// Creates a new identifier.
	/// </summary>
	/// <returns>An identifier that was never used before.</returns>
	public static GymRoutineId New() => new(Guid.CreateVersion7());
	#endregion

	#region Operators
	/// <summary>
	/// Checks whether one identifier sorts before another.
	/// </summary>
	/// <param name="left">The left operand; null sorts before every identifier.</param>
	/// <param name="right">The right operand; null sorts before every identifier.</param>
	/// <returns><see langword="true"/> when <paramref name="left"/> sorts before <paramref name="right"/>.</returns>
	public static bool operator <(GymRoutineId? left, GymRoutineId? right) => left is null ? right is not null : left.CompareTo(right) < 0;

	/// <summary>
	/// Checks whether one identifier does not sort after another.
	/// </summary>
	/// <param name="left">The left operand; null sorts before every identifier.</param>
	/// <param name="right">The right operand; null sorts before every identifier.</param>
	/// <returns><see langword="true"/> when <paramref name="left"/> does not sort after <paramref name="right"/>.</returns>
	public static bool operator <=(GymRoutineId? left, GymRoutineId? right) => left is null || left.CompareTo(right) <= 0;

	/// <summary>
	/// Checks whether one identifier sorts after another.
	/// </summary>
	/// <param name="left">The left operand; null sorts before every identifier.</param>
	/// <param name="right">The right operand; null sorts before every identifier.</param>
	/// <returns><see langword="true"/> when <paramref name="left"/> sorts after <paramref name="right"/>.</returns>
	public static bool operator >(GymRoutineId? left, GymRoutineId? right) => left is not null && left.CompareTo(right) > 0;

	/// <summary>
	/// Checks whether one identifier does not sort before another.
	/// </summary>
	/// <param name="left">The left operand; null sorts before every identifier.</param>
	/// <param name="right">The right operand; null sorts before every identifier.</param>
	/// <returns><see langword="true"/> when <paramref name="left"/> does not sort before <paramref name="right"/>.</returns>
	public static bool operator >=(GymRoutineId? left, GymRoutineId? right) => left is null ? right is null : left.CompareTo(right) >= 0;
	#endregion
}
