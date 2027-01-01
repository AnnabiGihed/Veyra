namespace Veyra.Application.Features.Retail.Imports;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles <see cref="ImportPricesCommand"/>.
/// </summary>
/// <param name="importer">The import.</param>
public sealed class ImportPricesCommandHandler(PriceImporter importer) : ICommandHandler<ImportPricesCommand, ImportRunView>
{
	#region Public Methods
	/// <inheritdoc />
	public async Task<Result<ImportRunView>> Handle(ImportPricesCommand request, CancellationToken cancellationToken)
	{
		var run = await importer.RunAsync(request.Source, request.Partition, cancellationToken).ConfigureAwait(false);
		return run.IsSuccess ? ImportRunView.From(run.Value) : run.ForwardFailure<ImportRunView>();
	}
	#endregion
}
