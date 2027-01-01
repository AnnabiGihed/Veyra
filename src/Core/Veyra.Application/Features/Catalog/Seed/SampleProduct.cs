namespace Veyra.Application.Features.Catalog.Seed;

using Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Describes a shipped pack of an ingredient.
/// </summary>
/// <param name="Ingredient">The key of the ingredient it holds.</param>
/// <param name="Details">The details without the ingredient.</param>
public sealed record SampleProduct(string Ingredient, ProductDetails Details);
