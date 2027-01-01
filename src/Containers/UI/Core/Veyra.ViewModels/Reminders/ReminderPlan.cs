namespace Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the outcome of reconciling reminders.
/// </summary>
/// <param name="Operations">The changes, cancellations first.</param>
/// <param name="Registry">What is registered once they succeed.</param>
public sealed record ReminderPlan(IReadOnlyList<ReminderOperation> Operations, ReminderRegistry Registry);
