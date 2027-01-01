namespace Veyra.Mobile.Export;

using Android.Content;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the account export where the person chooses in the Android document picker, which needs no storage
///               permission.
/// </summary>
public sealed class DocumentExportSaver : IExportSaver
{
	#region Constants
	/// <summary>
	/// The type of the export.
	/// </summary>
	private const string JsonType = "application/json";

	/// <summary>
	/// Truncates an existing document.
	/// </summary>
	private const string WriteAndTruncate = "wt";
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<bool> SaveAsync(string fileName, byte[] content, CancellationToken cancellationToken)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
		ArgumentNullException.ThrowIfNull(content);
		using var picker = new Intent(Intent.ActionCreateDocument);
		picker.AddCategory(Intent.CategoryOpenable);
		picker.SetType(JsonType);
		picker.PutExtra(Intent.ExtraTitle, fileName);
		var chosen = await ActivityRequests.StartForResultAsync(picker, cancellationToken).ConfigureAwait(false);
		var resolver = Android.App.Application.Context.ContentResolver;
		if (chosen?.Data is not { } target || resolver is null)
		{
			return false;
		}

		try
		{
			using var output = resolver.OpenOutputStream(target, WriteAndTruncate);
			if (output is null)
			{
				return false;
			}

			await output.WriteAsync(content, cancellationToken).ConfigureAwait(false);
			await output.FlushAsync(cancellationToken).ConfigureAwait(false);
			return true;
		}
		catch (Exception exception) when (exception is IOException or Java.IO.IOException or Java.Lang.SecurityException)
		{
			return false;
		}
	}
	#endregion
}
