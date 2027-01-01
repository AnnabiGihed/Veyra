namespace Veyra.Infrastructure.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Passes a stream on until more than the allowed number of bytes came out of it.
/// </summary>
/// <param name="inner">The stream read.</param>
/// <param name="maximumBytes">The most bytes allowed.</param>
/// <param name="what">What the limit protects, for the message.</param>
internal sealed class CappedStream(Stream inner, long maximumBytes, string what) : Stream
{
	#region Fields
	/// <summary>
	/// The bytes read so far.
	/// </summary>
	private long total;
	#endregion

	#region Properties
	/// <inheritdoc />
	public override bool CanRead => true;

	/// <inheritdoc />
	public override bool CanSeek => false;

	/// <inheritdoc />
	public override bool CanWrite => false;

	/// <inheritdoc />
	public override long Length => throw new NotSupportedException();

	/// <inheritdoc />
	public override long Position
	{
		get => total;
		set => throw new NotSupportedException();
	}
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public override int Read(byte[] buffer, int offset, int count) => Count(inner.Read(buffer, offset, count));

	/// <inheritdoc />
	public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
		Count(await inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(false));

	/// <inheritdoc />
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
		ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();

	/// <inheritdoc />
	public override void Flush()
	{
		// Nothing is ever written.
	}

	/// <inheritdoc />
	public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

	/// <inheritdoc />
	public override void SetLength(long value) => throw new NotSupportedException();

	/// <inheritdoc />
	public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Adds what was read and stops beyond the limit.
	/// </summary>
	/// <param name="read">The bytes of one read.</param>
	/// <returns>The same number.</returns>
	/// <exception cref="InvalidDataException">The limit is passed.</exception>
	private int Count(int read)
	{
		total += read;
		return total <= maximumBytes ? read : throw new InvalidDataException($"The {what} is larger than {maximumBytes} bytes.");
	}
	#endregion
}
