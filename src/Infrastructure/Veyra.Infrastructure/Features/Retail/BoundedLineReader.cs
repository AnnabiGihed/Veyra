namespace Veyra.Infrastructure.Features.Retail;

using System.Text;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the lines of a UTF-8 stream without ever holding more than one allowed line.
/// </summary>
/// <param name="stream">The stream.</param>
/// <param name="maximumLineBytes">The longest allowed line.</param>
internal sealed class BoundedLineReader(Stream stream, int maximumLineBytes) : IDisposable
{
	#region Constants
	/// <summary>
	/// The bytes asked from the stream at a time.
	/// </summary>
	private const int ChunkBytes = 16 * 1024;
	#endregion

	#region Fields
	/// <summary>
	/// The bytes read and not yet handed out.
	/// </summary>
	private readonly byte[] chunk = new byte[ChunkBytes];

	/// <summary>
	/// The start of the line being read.
	/// </summary>
	private readonly MemoryStream line = new();

	/// <summary>
	/// Where the unread part of the chunk starts.
	/// </summary>
	private int start;

	/// <summary>
	/// Where the read part of the chunk ends.
	/// </summary>
	private int end;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public void Dispose() => line.Dispose();

	/// <summary>
	/// Reads the next line.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The line without its ending, or <see langword="null"/> at the end of the stream.</returns>
	/// <exception cref="InvalidDataException">A line is longer than allowed.</exception>
	public async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
	{
		while (true)
		{
			if (start == end)
			{
				start = 0;
				end = await stream.ReadAsync(chunk, cancellationToken).ConfigureAwait(false);
				if (end == 0)
				{
					return line.Length == 0 ? null : Take();
				}
			}

			var newline = Array.IndexOf(chunk, (byte)'\n', start, end - start);
			var length = (newline < 0 ? end : newline) - start;
			if (line.Length + length > maximumLineBytes)
			{
				throw new InvalidDataException($"A line is longer than {maximumLineBytes} bytes.");
			}

			await line.WriteAsync(chunk.AsMemory(start, length), cancellationToken).ConfigureAwait(false);
			start += length;
			if (newline >= 0)
			{
				start++;
				return Take();
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Hands out the collected line and starts the next one.
	/// </summary>
	/// <returns>The line.</returns>
	private string Take()
	{
		var text = Encoding.UTF8.GetString(line.GetBuffer(), 0, (int)line.Length).Trim('\uFEFF', '\r');
		line.SetLength(0);
		return text;
	}
	#endregion
}
