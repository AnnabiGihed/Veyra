namespace Veyra.Web.Features.Shared.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the choices of an enumeration with readable words.
/// </summary>
public static class EnumChoices
{
	#region Public Methods
	/// <summary>
	/// Lists the values of an enumeration.
	/// </summary>
	/// <typeparam name="T">The enumeration.</typeparam>
	/// <returns>One choice per value, in declaration order.</returns>
	public static IReadOnlyList<Choice<T>> For<T>()
		where T : struct, Enum =>
		Enum.GetValues<T>().Select(value => new Choice<T>(value, Words(value.ToString()))).ToArray();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Splits a member name into words.
	/// </summary>
	/// <param name="name">The member name.</param>
	/// <returns>The words, with only the first capitalised.</returns>
	private static string Words(string name) =>
		string.Concat(name.Select((letter, index) => index > 0 && char.IsUpper(letter) ? $" {char.ToLowerInvariant(letter)}" : letter.ToString()));
	#endregion
}
