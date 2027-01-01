namespace Veyra.Infrastructure.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Configures the Open Prices import. It is switched off unless an installation turns it on.
/// </summary>
public sealed class OpenPricesOptions
{
	#region Constants
	/// <summary>
	/// The name of the configuration section these options bind to.
	/// </summary>
	public const string SectionName = "PriceSources:OpenPrices";

	/// <summary>
	/// The bytes of one mebibyte.
	/// </summary>
	private const int Mebibyte = 1024 * 1024;

	/// <summary>
	/// The default limit of a compressed file, in mebibytes.
	/// </summary>
	private const int DefaultCompressedMebibytes = 200;

	/// <summary>
	/// The default limit of an unpacked file, in mebibytes.
	/// </summary>
	private const int DefaultDecompressedMebibytes = 2048;

	/// <summary>
	/// The default limit of one line, in bytes.
	/// </summary>
	private const int DefaultLineBytes = 64 * 1024;

	/// <summary>
	/// The default limit of a whole read, in minutes.
	/// </summary>
	private const int DefaultMinutes = 30;
	#endregion

	#region Properties
	/// <summary>
	/// Gets or sets where the daily files are published.
	/// </summary>
	public Uri BaseAddress { get; set; } = new("https://prices.openfoodfacts.org");

	/// <summary>
	/// Gets or sets a value indicating whether the source is read.
	/// </summary>
	public bool IsEnabled { get; set; }

	/// <summary>
	/// Gets or sets how the application names itself to the source.
	/// </summary>
	public string UserAgent { get; set; } = "Veyra/1.0";

	/// <summary>
	/// Gets or sets the largest compressed file that is read.
	/// </summary>
	public long MaximumCompressedBytes { get; set; } = (long)DefaultCompressedMebibytes * Mebibyte;

	/// <summary>
	/// Gets or sets the largest unpacked file that is read.
	/// </summary>
	public long MaximumDecompressedBytes { get; set; } = (long)DefaultDecompressedMebibytes * Mebibyte;

	/// <summary>
	/// Gets or sets the longest line that is read.
	/// </summary>
	public int MaximumLineBytes { get; set; } = DefaultLineBytes;

	/// <summary>
	/// Gets or sets how long reading all files of one import may take.
	/// </summary>
	public TimeSpan TimeLimit { get; set; } = TimeSpan.FromMinutes(DefaultMinutes);
	#endregion
}
