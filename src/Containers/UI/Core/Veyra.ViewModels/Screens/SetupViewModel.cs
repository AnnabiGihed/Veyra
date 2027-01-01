namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Leads through the values the app needs, one step at a time. Every step can be skipped.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class SetupViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Fields
	/// <summary>
	/// The steps the person finished or skipped during this visit, which are not asked twice.
	/// </summary>
	private readonly HashSet<SetupStep> passed = [];

	/// <summary>
	/// The steps the server still misses, in the order to ask them.
	/// </summary>
	private IReadOnlyList<SetupStep> missing = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the step to show, or null while loading and after the last one.
	/// </summary>
	public SetupStep? Current => State == ScreenState.Ready && Remaining.Count > 0 ? Remaining[0] : null;

	/// <summary>
	/// Gets the number of the current step, starting at one.
	/// </summary>
	public int Position => passed.Count + 1;

	/// <summary>
	/// Gets how many steps this visit has. The number is only right once the features are chosen, because they decide the
	/// other steps.
	/// </summary>
	public int Total => passed.Count + Remaining.Count;

	/// <summary>
	/// Gets the steps that were skipped and still lack values.
	/// </summary>
	public IReadOnlyList<SetupStep> LeftOver => [.. missing.Where(passed.Contains)];

	/// <summary>
	/// Gets a value indicating whether no feature is on, so nothing else is asked and no reminder follows.
	/// </summary>
	public bool IsWithoutFeatures => missing.Contains(SetupStep.Features);

	/// <summary>
	/// Gets a value indicating whether the account had everything when the setup opened.
	/// </summary>
	public bool IsNothingAsked => State == ScreenState.Ready && passed.Count == 0 && Remaining.Count == 0;

	/// <summary>
	/// Gets the steps still to show.
	/// </summary>
	private IReadOnlyList<SetupStep> Remaining => [.. missing.Where(step => !passed.Contains(step))];
	#endregion

	#region Public Methods
	/// <summary>
	/// Moves on after the current step was saved; the server tells what is left, because chosen features add steps.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the next step is known.</returns>
	public async Task CompleteAsync(CancellationToken cancellationToken)
	{
		if (Current is not { } step)
		{
			return;
		}

		await LoadAsync(cancellationToken).ConfigureAwait(false);
		passed.Add(step);
		Notify();
	}

	/// <summary>
	/// Leaves the current step for later.
	/// </summary>
	public void Skip()
	{
		if (Current is { } step)
		{
			passed.Add(step);
			Notify();
		}
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var setup = await ReadAsync(Endpoints.Setup(), cancellationToken).ConfigureAwait(false);

		// A newer server may ask for a step this version has no form for.
		missing = [.. (setup?.Missing ?? []).Where(Enum.IsDefined)];
	}
	#endregion
}
