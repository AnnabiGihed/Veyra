namespace Veyra.ApiService.Features.Hosting;

using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;
using Pivot.Framework.Containers.API.RateLimiting;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Limits how often one client may call the API, to slow down guessing and protect the small server of the
///               first release.
/// </summary>
public static class RateLimits
{
	#region Constants
	/// <summary>
	/// The policy of anonymous sign-in endpoints, counted per client address.
	/// </summary>
	public const string SignIn = "sign-in";

	/// <summary>
	/// The policy of deletion without a session, counted per client address and apart from sign-in: the public web page
	/// reaches it, and whoever uses it up must not stop staff or phones from signing in.
	/// </summary>
	public const string AccountDeletion = "account-deletion";

	/// <summary>
	/// The policy of costly account actions such as export and deletion, counted per account.
	/// </summary>
	public const string AccountAction = "account-action";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers the limits.
	/// </summary>
	/// <param name="services">The service collection.</param>
	/// <param name="configuration">The host configuration with the optional limits.</param>
	/// <returns>The same service collection.</returns>
	public static IServiceCollection AddVeyraRateLimits(this IServiceCollection services, IConfiguration configuration)
	{
		ArgumentNullException.ThrowIfNull(services);
		ArgumentNullException.ThrowIfNull(configuration);
		var limits = configuration.GetSection(RateLimitOptions.SectionName).Get<RateLimitOptions>() ?? new RateLimitOptions();
		var addressKey = ClientIpPartitionKey.Create();
		services.AddPivotRateLimiting(options =>
		{
			options.AddPartitionedFixedWindowLimiter(SignIn, addressKey, () => Window(limits.SignInPermits, TimeSpan.FromMinutes(1)));
			options.AddPartitionedFixedWindowLimiter(AccountDeletion, addressKey, () => Window(limits.SignInPermits, TimeSpan.FromMinutes(1)));
			options.AddPartitionedFixedWindowLimiter(AccountAction, context => CallerKey(context, addressKey), () => Window(limits.AccountActionPermits, TimeSpan.FromHours(1)));
			options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
				RateLimitPartition.GetFixedWindowLimiter(CallerKey(context, addressKey), _ => Window(limits.GeneralPermits, TimeSpan.FromMinutes(1))));
		});
		return services;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Names the caller: the account when one is signed in, otherwise the address.
	/// </summary>
	/// <param name="context">The request.</param>
	/// <param name="addressKey">Reads the address.</param>
	/// <returns>The key, prefixed so that an account and an address never share a limit.</returns>
	private static string CallerKey(HttpContext context, Func<HttpContext, string> addressKey) =>
		context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value is { } account ? $"account:{account}" : $"address:{addressKey(context)}";

	/// <summary>
	/// Describes a window without a queue, so that a limited caller gets an answer at once.
	/// </summary>
	/// <param name="permits">The requests per window.</param>
	/// <param name="length">The length of the window.</param>
	/// <returns>The window.</returns>
	private static FixedWindowRateLimiterOptions Window(int permits, TimeSpan length) => new() { PermitLimit = permits, Window = length, QueueLimit = 0 };
	#endregion
}
