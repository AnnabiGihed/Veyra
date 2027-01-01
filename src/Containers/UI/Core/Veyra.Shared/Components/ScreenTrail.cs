namespace Veyra.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Remembers how the person came to the screen, so that Back leads there again and never through a screen twice.
///               The browser history cannot do this: it keeps every visit, also the ones Back itself made.
/// </summary>
public sealed class ScreenTrail
{
	#region Constants
	/// <summary>
	/// The address of Today, where every trail starts.
	/// </summary>
	private const string Start = "";
	#endregion

	#region Fields
	/// <summary>
	/// The addresses from the first screen to the current one.
	/// </summary>
	private readonly List<string> screens = [];
	#endregion

	#region Public Methods
	/// <summary>
	/// Follows a link on a screen. An address that is already on the trail cuts it back to there.
	/// </summary>
	/// <param name="path">The address of the new screen, without its query.</param>
	public void Follow(string path)
	{
		if (string.Equals(path, Start, StringComparison.Ordinal))
		{
			screens.Clear();
		}

		var visited = screens.IndexOf(path);
		if (visited >= 0)
		{
			screens.RemoveRange(visited + 1, screens.Count - visited - 1);
			return;
		}

		screens.Add(path);
	}

	/// <summary>
	/// Starts a new trail for a section opened from the navigation; Back then leads to Today.
	/// </summary>
	public void Restart() => screens.Clear();

	/// <summary>
	/// Takes the current screen off the trail, so that Back never leads to a screen the person went back from.
	/// </summary>
	public void Leave()
	{
		if (screens.Count > 0)
		{
			screens.RemoveAt(screens.Count - 1);
		}
	}

	/// <summary>
	/// Finds where Back leads.
	/// </summary>
	/// <param name="section">The address of the section the current screen belongs to.</param>
	/// <returns>The address, or <see langword="null"/> when Back leaves the app.</returns>
	public string? FindPrevious(string section)
	{
		if (screens.Count > 1)
		{
			return screens[^2];
		}

		var current = screens.Count == 0 ? Start : screens[0];
		if (string.Equals(current, Start, StringComparison.Ordinal))
		{
			return null;
		}

		// A part of a section that was opened directly, such as from a notification, leads to its section first.
		return string.Equals(current, section, StringComparison.Ordinal) ? Start : section;
	}
	#endregion
}
