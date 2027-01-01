namespace Veyra.ApiService.Tests.Features.Authentication;

using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Domain.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the admin client signs staff in and creates no account for anybody else.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class StaffClientSignInTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// A person who is not staff is refused through the admin client like any other refused sign-in, and nothing is stored.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_ThroughTheAdminClientWithoutBeingStaff_IsRefusedAndStoresNothing()
	{
		using var client = server.Api.CreateAnonymousClient();
		var subject = $"stranger-{Guid.NewGuid():N}";
		var idToken = await client.CreateIdTokenAsync(subject, TestGoogleIssuer.StaffAudience);

		await client.AssertFailsAsync(HttpStatusCode.Unauthorized, "Account.SignIn.Refused", HttpMethod.Post, "sessions", new { idToken });

		Assert.Equal(0, await CountAccountsAsync(subject));
	}

	/// <summary>
	/// A staff member who uses the phone app and the admin site keeps one account.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task SignIn_OfStaffThroughBothClients_KeepsOneAccount()
	{
		using var phone = server.Api.CreateAnonymousClient();
		using var admin = server.Api.CreateAnonymousClient();

		await phone.SignInAsync(ApiFactory.StaffSubject);
		await admin.SignInAsync(ApiFactory.StaffSubject, TestGoogleIssuer.StaffAudience);

		Assert.Equal(1, await CountAccountsAsync(ApiFactory.StaffSubject));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Counts the accounts of a subject.
	/// </summary>
	/// <param name="subject">The subject.</param>
	/// <returns>The number of accounts.</returns>
	private async Task<int> CountAccountsAsync(string subject)
	{
		using var scope = server.Api.Services.CreateScope();
		var database = scope.ServiceProvider.GetRequiredService<VeyraDbContext>();
		return await database.Set<Account>().CountAsync(account => account.Subject == subject).ConfigureAwait(false);
	}
	#endregion
}
