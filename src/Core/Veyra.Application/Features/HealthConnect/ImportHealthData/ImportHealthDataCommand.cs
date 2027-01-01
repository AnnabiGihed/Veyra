namespace Veyra.Application.Features.HealthConnect.ImportHealthData;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Imports a batch of Health Connect records; repeating it changes nothing.
/// </summary>
/// <param name="Batch">The records.</param>
public sealed record ImportHealthDataCommand(
	HealthBatch Batch) : ICommand<ImportTally>;
