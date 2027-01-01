namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The body mass index, as information only.
/// </summary>
/// <param name="Bmi">The index.</param>
/// <param name="Class">The explanatory class.</param>
/// <param name="PolicyVersion">The policy with the boundaries.</param>
/// <param name="IsReviewed">Whether it was approved.</param>
public sealed record BmiView(
	decimal Bmi,
	BmiClass Class,
	string PolicyVersion,
	bool IsReviewed);
