namespace Veyra.ApiService.Tests.Features.Shopping;

using System.Globalization;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the meal plans with exact amounts per day, which a generated plan cannot give a test.
/// </summary>
internal sealed class ScriptedMeals : IMealDemandReader
{
	#region Fields
	/// <summary>
	/// The needs.
	/// </summary>
	private readonly List<DemandEntry> entries = [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Plans a meal that uses grams of an ingredient.
	/// </summary>
	/// <param name="ingredientId">The ingredient.</param>
	/// <param name="day">The day of cooking.</param>
	/// <param name="grams">The amount.</param>
	public void Add(Guid ingredientId, DateOnly day, decimal grams) => entries.Add(new DemandEntry(ingredientId, grams, QuantityUnit.Gram, day, []));
	#endregion

	#region IMealDemandReader Implementation
	/// <inheritdoc />
	public Task<MealDemand> ReadAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken)
	{
		var within = entries.Where(entry => entry.UseOn >= first && entry.UseOn <= last).ToList();
		return Task.FromResult(new MealDemand(entries.Count.ToString(CultureInfo.InvariantCulture), within));
	}
	#endregion
}
