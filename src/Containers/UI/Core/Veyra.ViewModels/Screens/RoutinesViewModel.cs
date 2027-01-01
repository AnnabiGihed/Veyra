namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists, adds, edits, orders and removes the routine tasks.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class RoutinesViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the tasks in their order.
	/// </summary>
	public IReadOnlyList<RoutineTaskView> Tasks { get; private set; } = [];

	/// <summary>
	/// Gets the task being added or edited.
	/// </summary>
	public RoutineTaskForm Form { get; private set; } = new();
	#endregion

	#region Public Methods
	/// <summary>
	/// Puts a saved task in the form.
	/// </summary>
	/// <param name="task">The routine to change.</param>
	public void Edit(RoutineTaskView task)
	{
		Form = RoutineTaskForm.From(task);
		Notify();
	}

	/// <summary>
	/// Empties the form for a new task.
	/// </summary>
	public void StartNew()
	{
		Form = new RoutineTaskForm();
		Notify();
	}

	/// <summary>
	/// Saves the task in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task SaveAsync(CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(Form.Name))
		{
			Say("Sleep.TaskNameMissing", isProblem: true);
			return;
		}

		if (!Form.Days.Any())
		{
			Say("Routines.DaysMissing", isProblem: true);
			return;
		}

		if (Form.Minutes is null)
		{
			SayFillIn();
			return;
		}

		var request = Form.Id is { } id
			? Endpoints.UpdateRoutineTask(id, Form.ToRequest())
			: Endpoints.CreateRoutineTask(Form.ToRequest());
		if (await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			StartNew();
		}
	}

	/// <summary>
	/// Removes a task.
	/// </summary>
	/// <param name="id">The identifier of the routine task to remove.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public async Task RemoveAsync(Guid id, CancellationToken cancellationToken)
	{
		if (await ApplyAsync(Endpoints.DeleteRoutineTask(id), cancellationToken).ConfigureAwait(false) && Form.Id == id)
		{
			StartNew();
		}
	}

	/// <summary>
	/// Moves a task one place.
	/// </summary>
	/// <param name="id">The identifier of the routine task to move.</param>
	/// <param name="offset">Minus one for earlier, one for later.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task MoveAsync(Guid id, int offset, CancellationToken cancellationToken)
	{
		var order = Tasks.Select(task => task.Id).ToList();
		var from = order.IndexOf(id);
		var to = from + offset;
		if (from < 0 || to < 0 || to >= order.Count)
		{
			return Task.CompletedTask;
		}

		(order[from], order[to]) = (order[to], order[from]);
		return ApplyAsync(Endpoints.ReorderRoutineTasks(new ReorderRoutineTasksRequest(order)), cancellationToken);
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Tasks.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var tasks = await ReadAsync(Endpoints.RoutineTasks(), cancellationToken).ConfigureAwait(false) ?? [];
		Tasks = tasks.OrderBy(task => task.Position).ToList();
	}
	#endregion
}
