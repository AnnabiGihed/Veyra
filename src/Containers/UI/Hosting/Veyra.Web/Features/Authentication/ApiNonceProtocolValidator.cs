namespace Veyra.Web.Features.Authentication;

using Microsoft.IdentityModel.Protocols.OpenIdConnect;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Makes the OpenID Connect handler use a challenge of the API as its nonce, through the virtual method that
///               the handler calls before it writes its nonce cookie. The handler still checks that the ID token carries
///               the value of that cookie, and the API checks that it issued the value and spends it.
/// </summary>
public sealed class ApiNonceProtocolValidator : OpenIdConnectProtocolValidator
{
	#region Constants
	/// <summary>
	/// The request item that holds the challenge of the current sign-in.
	/// </summary>
	private const string NonceItem = "Veyra.SignInNonce";
	#endregion

	#region Fields
	/// <summary>
	/// Gives the current request.
	/// </summary>
	private readonly IHttpContextAccessor accessor;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="ApiNonceProtocolValidator"/> class.
	/// </summary>
	/// <param name="accessor">Gives the current request.</param>
	/// <param name="standard">The validator of the handler, whose lifetime and state checks are kept.</param>
	public ApiNonceProtocolValidator(IHttpContextAccessor accessor, OpenIdConnectProtocolValidator standard)
	{
		ArgumentNullException.ThrowIfNull(accessor);
		ArgumentNullException.ThrowIfNull(standard);
		this.accessor = accessor;
		NonceLifetime = standard.NonceLifetime;
		RequireStateValidation = standard.RequireStateValidation;

		// A challenge of the API carries no timestamp; its own expiry and the nonce cookie limit its age.
		RequireTimeStampInNonce = false;
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Records the challenge that the current sign-in must use.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <param name="nonce">The challenge of the API.</param>
	public static void Use(HttpContext context, string nonce)
	{
		ArgumentNullException.ThrowIfNull(context);
		context.Items[NonceItem] = nonce;
	}

	/// <inheritdoc />
	/// <exception cref="InvalidOperationException">A sign-in was started without a challenge of the API.</exception>
	public override string GenerateNonce() =>
		accessor.HttpContext?.Items[NonceItem] as string
			?? throw new InvalidOperationException("A Google sign-in may only start at /signin, which asks the API for a challenge.");
	#endregion
}
