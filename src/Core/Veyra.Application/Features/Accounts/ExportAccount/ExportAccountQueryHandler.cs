namespace Veyra.Application.Features.Accounts.ExportAccount;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Accounts.Abstractions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Collects the export from every module.
/// </summary>
/// <param name="context">The signed-in account.</param>
/// <param name="sources">The modules that hold private records.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportAccountQueryHandler(IAccountContext context, IEnumerable<IAccountDataSource> sources, TimeProvider clock)
	: IQueryHandler<ExportAccountQuery, AccountExport>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<AccountExport>> Handle(ExportAccountQuery request, CancellationToken cancellationToken)
	{
		var sections = new SortedDictionary<string, object>(StringComparer.Ordinal);
		foreach (var source in sources)
		{
			sections[source.Section] = await source.ReadAsync(context.AccountId, cancellationToken).ConfigureAwait(false);
		}

		return new AccountExport(clock.GetUtcNow(), sections);
	}
	#endregion
}
