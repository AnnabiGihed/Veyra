namespace Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the database schema of each module.
/// </summary>
internal static class Schemas
{
	#region Constants
	/// <summary>
	/// Accounts, device sessions, sign-in challenges and feature choices.
	/// </summary>
	public const string Accounts = "accounts";

	/// <summary>
	/// Receipts, erasure records and queued events.
	/// </summary>
	public const string Operations = "operations";

	/// <summary>
	/// Sleep, routines, overrides, proposals and confirmed plans.
	/// </summary>
	public const string Planning = "planning";

	/// <summary>
	/// The schema of health profiles, weights, targets, guidance and check-ins.
	/// </summary>
	public const string Health = "health";

	/// <summary>
	/// The schema of water, activity and supplement tracking.
	/// </summary>
	public const string Tracking = "tracking";

	/// <summary>
	/// Shared and custom ingredients, foods and recipes.
	/// </summary>
	public const string Catalog = "catalog";

	/// <summary>
	/// Meal preferences and plans.
	/// </summary>
	public const string Meals = "meals";

	/// <summary>
	/// Stored food and its history.
	/// </summary>
	public const string Pantry = "pantry";

	/// <summary>
	/// Shared chains, stores, products, prices and imports.
	/// </summary>
	public const string Retail = "retail";

	/// <summary>
	/// Shopping choices and lists.
	/// </summary>
	public const string Shopping = "shopping";

	/// <summary>
	/// Reminder choices, push devices and attempts.
	/// </summary>
	public const string Notifications = "notifications";
	#endregion
}
