namespace Veyra.Application.Features.HealthConnect.ImportHealthData;

using FluentValidation;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the input of <see cref="ImportHealthDataCommand"/>.
/// </summary>
public sealed class ImportHealthDataCommandValidator : AbstractValidator<ImportHealthDataCommand>
{
	#region Constants
	/// <summary>
	/// The most records of one import.
	/// </summary>
	public const int MaximumRecords = 500;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ImportHealthDataCommandValidator"/> class.
	/// </summary>
	public ImportHealthDataCommandValidator()
	{
		RuleFor(command => command.Batch.Weights).NotNull();
		RuleFor(command => command.Batch.Sleep).NotNull();
		RuleFor(command => command.Batch.Activities).NotNull();
		RuleFor(command => command.Batch.Steps).NotNull();
		RuleForEach(command => command.Batch.Weights).NotNull();
		RuleForEach(command => command.Batch.Sleep).NotNull();
		RuleForEach(command => command.Batch.Activities).NotNull();
		RuleForEach(command => command.Batch.Steps).NotNull();
		RuleFor(command => command.Batch.Count)
			.LessThanOrEqualTo(MaximumRecords)
			.When(command => command.Batch is { Weights: not null, Sleep: not null, Activities: not null, Steps: not null });
	}
	#endregion
}
