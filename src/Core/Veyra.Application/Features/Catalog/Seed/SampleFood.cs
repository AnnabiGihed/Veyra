namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Describes a shipped food that can be logged.
/// </summary>
/// <param name="Key">The stable name its identifier derives from.</param>
/// <param name="Ingredient">The key of the ingredient it is, or <see langword="null"/> for a prepared food.</param>
/// <param name="Details">The details without the ingredient.</param>
public sealed record SampleFood(string Key, string? Ingredient, FoodDetails Details);
