namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records professional guidance, previews its effect, applies, revises and ends it.
/// </summary>
/// <param name="services">The services every screen uses.</param>
public sealed class GuidanceViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets the recorded guidance.
	/// </summary>
	public IReadOnlyList<GuidanceView> Items { get; private set; } = [];

	/// <summary>
	/// Gets what guidance can leave out of meals.
	/// </summary>
	public IReadOnlyList<GuidanceExclusionEntry> Exclusions { get; private set; } = [];

	/// <summary>
	/// Gets the guidance being written down.
	/// </summary>
	public GuidanceForm Form { get; private set; } = new();

	/// <summary>
	/// Gets the previewed guidance.
	/// </summary>
	public Guid? PreviewedId { get; private set; }

	/// <summary>
	/// Gets what the previewed guidance would change.
	/// </summary>
	public GuidancePreview? Preview { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Puts saved guidance in the form to revise it.
	/// </summary>
	/// <param name="guidance">The guidance to revise.</param>
	public void Edit(GuidanceView guidance)
	{
		Form = GuidanceForm.From(guidance);
		Notify();
	}

	/// <summary>
	/// Empties the form for new guidance.
	/// </summary>
	public void StartNew()
	{
		Form = new GuidanceForm();
		Notify();
	}

	/// <summary>
	/// Saves the guidance in the form.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task SaveAsync(CancellationToken cancellationToken)
	{
		if (Form.ReceivedOn is null)
		{
			SayFillIn();
			return;
		}

		var request = Form.Id is { } id
			? Endpoints.ReviseGuidance(id, new ReviseGuidanceRequest(Form.ToRequest(), Form.Version))
			: Endpoints.CreateGuidance(Form.ToRequest());
		if (await ApplyAsync(request, cancellationToken).ConfigureAwait(false))
		{
			Preview = null;
			StartNew();
		}
	}

	/// <summary>
	/// Shows what applying guidance would change.
	/// </summary>
	/// <param name="id">The guidance.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the preview is shown.</returns>
	public async Task PreviewAsync(Guid id, CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(Endpoints.PreviewGuidance(id), cancellationToken).ConfigureAwait(false);
		Preview = result.Value;
		PreviewedId = result.Value is null ? null : id;
		Notify();
	}

	/// <summary>
	/// Applies the previewed guidance.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the outcome is shown.</returns>
	public async Task ApplyPreviewedAsync(CancellationToken cancellationToken)
	{
		if (PreviewedId is not { } id || Preview is not { IsWithinBounds: true })
		{
			return;
		}

		if (await ApplyAsync(Endpoints.ApplyGuidance(id), cancellationToken).ConfigureAwait(false))
		{
			Preview = null;
			PreviewedId = null;
			Notify();
		}
	}

	/// <summary>
	/// Ends guidance.
	/// </summary>
	/// <param name="id">The guidance.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the list is read again.</returns>
	public Task EndAsync(Guid id, CancellationToken cancellationToken) => ApplyAsync(Endpoints.EndGuidance(id), cancellationToken);
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Items.Count > 0;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		Items = await ReadAsync(Endpoints.Guidance(), cancellationToken).ConfigureAwait(false) ?? [];
		if (State is not (ScreenState.FeatureOff or ScreenState.Failed))
		{
			Exclusions = await ReadAsync(Endpoints.GuidanceExclusions(), cancellationToken).ConfigureAwait(false) ?? [];
		}
	}
	#endregion
}
