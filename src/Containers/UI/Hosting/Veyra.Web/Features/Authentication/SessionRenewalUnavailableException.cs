namespace Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says that a call was not sent because the sign-in could not be renewed just now, although it has not
///               ended. The caller catches it to show that the call can be tried again.
/// </summary>
public sealed class SessionRenewalUnavailableException : Exception
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="SessionRenewalUnavailableException"/> class.
	/// </summary>
	public SessionRenewalUnavailableException()
		: this("The sign-in could not be renewed just now.")
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SessionRenewalUnavailableException"/> class with what failed.
	/// </summary>
	/// <param name="message">What failed.</param>
	public SessionRenewalUnavailableException(string message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="SessionRenewalUnavailableException"/> class with its cause.
	/// </summary>
	/// <param name="message">What failed.</param>
	/// <param name="innerException">The cause.</param>
	public SessionRenewalUnavailableException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
	#endregion
}
