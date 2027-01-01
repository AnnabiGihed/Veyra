namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the working hours of one date.
/// </summary>
/// <param name="Start">The start of work.</param>
/// <param name="End">The end of work.</param>
public sealed record TimeSpanOfWork(TimeOnly Start, TimeOnly End);
