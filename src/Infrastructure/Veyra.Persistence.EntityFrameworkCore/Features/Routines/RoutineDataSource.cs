namespace Veyra.Persistence.EntityFrameworkCore.Features.Routines;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Exports the routine tasks, removed ones included.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class RoutineDataSource(VeyraDbContext dbContext) : IAccountDataSource
{
	#region Properties
	/// <inheritdoc />
	public string Section => "routines";
	#endregion

	#region IAccountDataSource Implementation
	/// <inheritdoc />
	public async Task<object> ReadAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var tasks = await dbContext.Set<RoutineTask>().AsNoTracking()
			.Where(task => task.AccountId == accountId)
			.OrderBy(task => task.Position)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);
		var names = tasks.ToDictionary(task => task.Id, task => task.Name);
		return new
		{
			tasks = tasks.Select(task => new
			{
				task.Name,
				task.Category,
				task.DurationMinutes,
				task.IsRequired,
				task.Placement,
				Days = task.Days.ToDays(),
				DependsOn = task.DependsOnId is { } dependency ? names.GetValueOrDefault(dependency) : null,
				task.Position,
				task.IsArchived,
			}).ToList(),
		};
	}
	#endregion
}
