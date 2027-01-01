namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes an ingredient amount of a sample recipe.
/// </summary>
/// <param name="Ingredient">The key of the ingredient.</param>
/// <param name="Quantity">The amount.</param>
/// <param name="Unit">The unit.</param>
/// <param name="IsOptional">Whether the dish works without it.</param>
/// <param name="Substitutes">The keys of what can take its place.</param>
public sealed record SampleLine(string Ingredient, decimal Quantity, MeasureUnit Unit, bool IsOptional, IReadOnlyList<string> Substitutes);
