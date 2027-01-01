namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores planned days as a JSON snapshot.
/// </summary>
internal static class DayPlanColumnExtensions
{
	#region Public Methods
	/// <summary>
	/// Maps planned days to a jsonb column. The snapshot is replaced as a whole and compared by its text.
	/// </summary>
	/// <param name="property">The days.</param>
	public static void StoredAsSnapshot(this PropertyBuilder<IReadOnlyList<DayPlan>> property)
	{
		var comparer = new ValueComparer<IReadOnlyList<DayPlan>>(
			(left, right) => Write(left!) == Write(right!), // The column is required, so EF Core compares no null.
			days => Write(days).GetHashCode(StringComparison.Ordinal),
			days => Read(Write(days)));
		property.HasColumnType("jsonb").HasConversion(days => Write(days), text => Read(text), comparer);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Serializes days.
	/// </summary>
	/// <param name="days">The days.</param>
	/// <returns>The text.</returns>
	private static string Write(IReadOnlyList<DayPlan> days) => JsonSerializer.Serialize(days, JsonSerializerOptions.Web);

	/// <summary>
	/// Deserializes days.
	/// </summary>
	/// <param name="text">The text.</param>
	/// <returns>The days.</returns>
	private static List<DayPlan> Read(string text) =>
		JsonSerializer.Deserialize<List<DayPlan>>(text, JsonSerializerOptions.Web) ?? [];
	#endregion
}
