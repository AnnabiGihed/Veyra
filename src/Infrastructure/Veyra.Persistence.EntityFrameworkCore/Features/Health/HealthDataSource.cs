namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the health data of an account to its export, without internal keys.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class HealthDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "health";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var profiles = await dbContext.Set<HealthProfile>().AsNoTracking()
			.Where(row => row.Id == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var weights = await dbContext.Set<WeightEntry>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var goals = await dbContext.Set<WeightGoal>().AsNoTracking()
			.Where(row => row.Id == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var targets = await dbContext.Set<NutritionTarget>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var guidance = await dbContext.Set<ProfessionalGuidance>().AsNoTracking()
			.Where(row => row.AccountId == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var checkIns = await dbContext.Set<HealthCheckIn>().AsNoTracking()
			.Where(row => row.Id == accountId)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		return new
		{
			Profile = profiles.Select(row => row.ToDetails()),
			Weights = weights.OrderBy(row => row.Date).Select(row => new { row.Date, row.WeightKg, row.Source, row.SourceId }),
			Goal = goals.Select(row => row.ToDetails()),
			Targets = targets.OrderBy(row => row.ProposedAtUtc).Select(row => new { row.EffectiveDate, row.Kcal, row.ProteinGrams, row.WaterMl, row.Origin, row.Status, row.PolicyVersion, row.IsReviewed, row.ProposedAtUtc, row.DecidedAtUtc, row.Reasons }),
			Guidance = guidance.Select(row => new { row.Status, row.AppliedRevision, row.EndedAtUtc, Revisions = row.Revisions.OrderBy(revision => revision.Number).Select(revision => new { revision.Number, Content = revision.ToContent(), revision.SavedAtUtc }) }),
			CheckIns = checkIns.Select(row => new { row.IsEnabled, row.IntervalMonths, row.Topics, row.LastAnsweredOn, Answers = row.Answers.Select(answer => new { answer.Topic, answer.Outcome, answer.PlannedOn, answer.Notes, answer.AnsweredOn }) }),
		};
	}
	#endregion
}
