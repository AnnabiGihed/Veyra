namespace Veyra.Domain.Features.Catalog;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds an EAN-8 or EAN-13 code whose check digit is correct.
/// </summary>
public sealed record Barcode
{
	#region Constants
	/// <summary>
	/// The length of the longest code.
	/// </summary>
	public const int MaximumLength = 13;

	/// <summary>
	/// The length of the short code.
	/// </summary>
	private const int ShortLength = 8;

	/// <summary>
	/// The weight of every second digit of the checksum.
	/// </summary>
	private const int AlternateWeight = 3;

	/// <summary>
	/// The base of the check digit.
	/// </summary>
	private const int Modulus = 10;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the digits.
	/// </summary>
	public string Value { get; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Barcode"/> class.
	/// </summary>
	/// <param name="value">The checked digits.</param>
	private Barcode(string value) => Value = value;
	#endregion

	#region Factory Methods
	/// <summary>
	/// Checks the length and check digit of a code.
	/// </summary>
	/// <param name="value">The digits.</param>
	/// <returns>The barcode, or <c>Catalog.Barcode.Invalid</c>.</returns>
	public static Result<Barcode> Create(string? value) =>
		IsValid(value) ? new Barcode(value!) : Result.Failure<Barcode>(CatalogErrors.BarcodeInvalid); // A valid value is never null.
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks the length, the digits and the check digit.
	/// </summary>
	/// <param name="value">The digits.</param>
	/// <returns><see langword="true"/> when the code is valid.</returns>
	private static bool IsValid(string? value)
	{
		if (value is not { Length: ShortLength or MaximumLength } || !value.All(char.IsAsciiDigit))
		{
			return false;
		}

		// Weights alternate from the digit left of the check digit, which gets the higher weight.
		var sum = value.Reverse().Skip(1).Select((digit, index) => (digit - '0') * (index % 2 == 0 ? AlternateWeight : 1)).Sum();
		return (Modulus - (sum % Modulus)) % Modulus == value[^1] - '0';
	}
	#endregion
}
