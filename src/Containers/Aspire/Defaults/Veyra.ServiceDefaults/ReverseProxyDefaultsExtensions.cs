namespace Veyra.ServiceDefaults;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Pivot.Framework.Containers.AspNetCore.ReverseProxy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers the trust in the reverse proxy for every web host. The proxy shares a network with other
///               applications, so it is recognised by a key and not by its address (ADR-0019).
/// </summary>
public static class ReverseProxyDefaultsExtensions
{
	#region Constants
	/// <summary>
	/// The header in which the proxy of Veyra sends its key, unless the settings name another.
	/// </summary>
	public const string KeyHeaderName = "X-Veyra-Proxy-Key";
	#endregion

	#region Public Methods
	/// <summary>
	/// Binds the ReverseProxy section. A Production host without ReverseProxy:Key does not start.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <returns>The same builder.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
	public static IHostApplicationBuilder AddVeyraReverseProxyTrust(this IHostApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		var section = builder.Configuration.GetSection(ReverseProxyTrustOptions.SectionName);
		builder.Services.AddPivotReverseProxyTrust(
			section,
			options => options.KeyHeaderName = section[nameof(ReverseProxyTrustOptions.KeyHeaderName)] ?? KeyHeaderName);
		return builder;
	}
	#endregion
}
