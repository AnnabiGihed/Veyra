namespace Veyra.Application.Features.Retail.Imports;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Handles the waiting imports.
/// </summary>
/// <param name="importer">Imports the prices.</param>
public sealed class ImportPendingPricesCommandHandler(PriceImporter importer) : ICommandHandler<ImportPendingPricesCommand>
{
	#region Public Methods
	/// <inheritdoc />
	public Task<Result> Handle(ImportPendingPricesCommand request, CancellationToken cancellationToken) => importer.RunPendingAsync(cancellationToken);
	#endregion
}
