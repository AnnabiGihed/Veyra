namespace Veyra.Domain.Features.Retail;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the errors of stores, products, prices and imports.
/// </summary>
public static class RetailErrors
{
	#region Static Instances
	/// <summary>
	/// The chain does not exist.
	/// </summary>
	public static readonly Error ChainUnknown = new("Retail.Chain.Unknown", "The shop chain does not exist.");

	/// <summary>
	/// The store does not exist.
	/// </summary>
	public static readonly Error StoreNotFound = new("Retail.Store.NotFound", "The store does not exist.");

	/// <summary>
	/// The store has values outside the limits.
	/// </summary>
	public static readonly Error StoreInvalid = new("Retail.Store.Invalid", "The store needs a name, an address, a position and opening hours within a day.");

	/// <summary>
	/// The product does not exist.
	/// </summary>
	public static readonly Error ProductNotFound = new("Retail.Product.NotFound", "The product does not exist.");

	/// <summary>
	/// The product has values outside the limits.
	/// </summary>
	public static readonly Error ProductInvalid = new("Retail.Product.Invalid", "The product needs a name, a positive pack size, a source and a valid barcode.");

	/// <summary>
	/// Another product has the barcode.
	/// </summary>
	public static readonly Error BarcodeTaken = new("Retail.Product.BarcodeTaken", "Another product has this barcode.");

	/// <summary>
	/// The record changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Retail.Record.VersionMismatch", "The record changed. Read it again.");

	/// <summary>
	/// The grant has values outside the limits.
	/// </summary>
	public static readonly Error GrantInvalid = new("Retail.Source.Invalid", "An approved source needs a name and a reference to its evidence.");

	/// <summary>
	/// The source may not be imported.
	/// </summary>
	public static readonly Error ImportNotGranted = new("Retail.Import.NotGranted", "The source has no approved grant in force, or it is switched off.");

	/// <summary>
	/// No source has the name.
	/// </summary>
	public static readonly Error SourceUnknown = new("Retail.Import.SourceUnknown", "No price source has this name.");

	/// <summary>
	/// The source could not be reached.
	/// </summary>
	public static readonly Error SourceUnreachable = new("Retail.Import.Unreachable", "The price source could not be read.");

	/// <summary>
	/// The run does not exist.
	/// </summary>
	public static readonly Error ImportAlreadyRunning = new("Retail.Import.AlreadyRunning", "An import of this source is already running.");

	/// <summary>
	/// The run ended before it could finish.
	/// </summary>
	public static readonly Error ImportInterrupted = new("Retail.Import.Interrupted", "The import stopped before it finished.");

	/// <summary>
	/// No run has the identifier.
	/// </summary>
	public static readonly Error RunNotFound = new("Retail.Import.NotFound", "The import run does not exist.");

	/// <summary>
	/// Only a failed run can be retried.
	/// </summary>
	public static readonly Error RunNotFailed = new("Retail.Import.NotFailed", "Only a failed import can be retried.");

	/// <summary>
	/// The observation does not exist.
	/// </summary>
	public static readonly Error ObservationNotFound = new("Retail.Price.NotFound", "The price observation does not exist.");

	/// <summary>
	/// The observation has values outside the limits.
	/// </summary>
	public static readonly Error ObservationInvalid = new("Retail.Price.Invalid", "A price needs a known barcode, a store or a chain with its zone, an amount above 0 and at most 500 euro, a past observation time and a promotion below the shelf price.");

	/// <summary>
	/// The observation was replaced before.
	/// </summary>
	public static readonly Error ObservationReplaced = new("Retail.Price.Replaced", "The observation was already replaced.");

	/// <summary>
	/// The store search names no way of searching, both, or values out of range.
	/// </summary>
	public static readonly Error SearchInvalid = new("Retail.Store.SearchInvalid", "Give either a position on earth, with a radius from 1 to 50 kilometres if wanted, or at least 2 characters of a name or address.");
	#endregion
}
