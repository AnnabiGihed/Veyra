namespace Veyra.Web.Tests.Features.AccountDeletion;

using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the account deletion of the real web host: the Google sign-in that admits nobody, the
///               confirmation and the deletion (ADR-0020).
/// </summary>
public sealed partial class AccountDeletionTests
{
	#region Constants
	/// <summary>
	/// The challenge of a deletion.
	/// </summary>
	private const string Challenge = "api-issued-deletion-nonce-7c31e9";

	/// <summary>
	/// The API path under which an account deletion is requested.
	/// </summary>
	private const string DeletionCall = "api/v1/account-deletions";

	/// <summary>
	/// The cookie of the attempt.
	/// </summary>
	private const string AttemptCookie = "__Host-veyra-deletion=";
	#endregion

	#region Start Tests
	/// <summary>
	/// The Google request carries the deletion challenge of the API and always asks which account.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Start_UsesTheDeletionChallengeAndAsksForTheAccount()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(Relative("/account-deletion/start"));

		var query = QueryHelpers.ParseQuery(response.Headers.Location?.Query);
		Assert.Equal(Challenge, query["nonce"]);
		Assert.Equal("select_account", query["prompt"]);
		Assert.Equal("S256", query["code_challenge_method"]);
		Assert.Equal($"{DeletionCall}/challenges", Assert.Single(host.Api.Calls).Path);
		using var signIn = await browser.GetAsync(Relative("/signin"));
		Assert.False(QueryHelpers.ParseQuery(signIn.Headers.Location?.Query).ContainsKey("prompt"));
	}

	/// <summary>
	/// Without a challenge of the API nobody is sent to Google, and the page says that nothing happened.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Start_WhenTheApiGivesNoChallenge_GoesBackToThePage()
	{
		using var host = CreateHost();
		host.Api.Answer($"POST {DeletionCall}/challenges", new { title = "Busy" }, HttpStatusCode.TooManyRequests);
		using var browser = host.CreateBrowser();

		using var response = await browser.GetAsync(Relative("/account-deletion/start"));

		Assert.Equal("/account-deletion?problem=SignIn", response.Headers.Location?.OriginalString);
	}

	/// <summary>
	/// Without Google settings the page offers no button and the start explains why.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Page_WithoutGoogleSettings_HidesTheButton()
	{
		var settings = WebFactory.Settings();
		settings.Remove("Authentication:Google:ClientId");
		using var host = new WebFactory(Environments.Development, settings);
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(Relative("/account-deletion"));
		using var start = await browser.GetAsync(Relative("/account-deletion/start"));

		Assert.DoesNotContain("/account-deletion/start", page, StringComparison.Ordinal);
		Assert.Contains("Delete your Veyra account", page, StringComparison.Ordinal);
		Assert.Equal("/not-configured", start.Headers.Location?.OriginalString);
	}
	#endregion

	#region Callback Tests
	/// <summary>
	/// Even for a staff account the callback starts no session of the back office and none of the API.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Callback_OfADeletion_AdmitsNobody()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();

		using var callback = await SignInToDeleteAsync(host, browser);

		Assert.Equal("/account-deletion/confirm", callback.Headers.Location?.OriginalString);
		var cookies = callback.Headers.GetValues("Set-Cookie").ToArray();
		Assert.DoesNotContain(cookies, value => value.StartsWith("__Host-veyra-admin=", StringComparison.Ordinal));
		var cookie = Assert.Single(cookies, value => value.StartsWith(AttemptCookie, StringComparison.Ordinal));
		Assert.Contains("; secure", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.Contains("; httponly", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.Contains("; samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("expires=", cookie, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain(host.Google.IdToken, cookie, StringComparison.Ordinal);
		Assert.DoesNotContain(host.Api.Calls, call => call.Path.StartsWith("api/v1/sessions", StringComparison.Ordinal));
		using var overview = await browser.GetAsync(Relative("/"));
		Assert.Equal(HttpStatusCode.Redirect, overview.StatusCode);
	}

	/// <summary>
	/// A staff member who is signed in keeps that session through the Google sign-in of a deletion.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Callback_WithASessionOfTheBackOffice_KeepsIt()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var signedIn = await CompleteGoogleAsync(host, browser, "/signin", "api-issued-sign-in-nonce");

		using var callback = await SignInToDeleteAsync(host, browser);

		using var overview = await browser.GetAsync(Relative("/"));
		Assert.Equal(HttpStatusCode.OK, overview.StatusCode);
		Assert.Single(host.Api.Calls, call => string.Equals(call.Path, "api/v1/sessions", StringComparison.Ordinal));
	}

	/// <summary>
	/// Cancelling at Google leads back to the deletion page, not to the page of a refused staff sign-in.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Callback_CancelledAtGoogle_GoesBackToThePage()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var challenge = await browser.GetAsync(Relative("/account-deletion/start"));
		var query = QueryHelpers.ParseQuery(challenge.Headers.Location?.Query);
		using var denial = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["error"] = "access_denied",
			["state"] = query["state"].ToString(),
		});

		using var callback = await browser.PostAsync(Relative("/signin-pivot-google"), denial);

		Assert.Equal("/account-deletion?problem=SignIn", callback.Headers.Location?.OriginalString);
	}
	#endregion

	#region Confirmation Tests
	/// <summary>
	/// The confirmation shows the address as text, holds no token, is not stored and deletes nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Confirm_ShowsTheAddressAndDeletesNothing()
	{
		using var host = CreateHost();
		host.Google.Email = "<script>x</script>@example.test";
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);

		using var response = await browser.GetAsync(Relative("/account-deletion/confirm"));
		var page = await response.Content.ReadAsStringAsync();

		Assert.Contains("&lt;script&gt;x&lt;/script&gt;@example.test", page, StringComparison.Ordinal);
		Assert.DoesNotContain("<script>x", page, StringComparison.Ordinal);
		Assert.DoesNotContain(host.Google.IdToken, page, StringComparison.Ordinal);
		Assert.Contains("href=\"/account-deletion/start\"", page, StringComparison.Ordinal);
		Assert.True(response.Headers.CacheControl?.NoStore);
		Assert.DoesNotContain(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
	}

	/// <summary>
	/// A visit of the confirmation without a sign-in offers nothing to confirm.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Confirm_WithoutASignIn_HasNoForm()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(Relative("/account-deletion/confirm"));

		Assert.Contains("There is nothing to confirm.", page, StringComparison.Ordinal);
		Assert.DoesNotContain("<form", page, StringComparison.Ordinal);
	}

	/// <summary>
	/// The confirmation sends the ID token once and ends the attempt, so that a second post does nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_Confirmed_DeletesOnceAndEndsTheAttempt()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);
		var shown = await ReadConfirmationAsync(browser);

		using var response = await DecideAsync(browser, shown, "delete");
		using var repeated = await DecideAsync(browser, shown, "delete");

		Assert.Equal("/account-deletion/done", response.Headers.Location?.OriginalString);
		Assert.True(response.Headers.CacheControl?.NoStore);
		Assert.Contains(response.Headers.GetValues("Set-Cookie"), value => value.StartsWith($"{AttemptCookie};", StringComparison.Ordinal));
		var deletion = Assert.Single(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
		Assert.Contains(host.Google.IdToken, deletion.Body, StringComparison.Ordinal);
		Assert.Null(deletion.Bearer);
		Assert.Equal("/account-deletion?problem=Expired", repeated.Headers.Location?.OriginalString);
		var done = await browser.GetStringAsync(Relative("/account-deletion/done"));
		Assert.Contains("If a Veyra account existed for this Google account, it is deleted.", done, StringComparison.Ordinal);
	}

	/// <summary>
	/// A cancellation ends the attempt, so that nothing can be deleted with it afterwards.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_Cancelled_DeletesNothingAndEndsTheAttempt()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);
		var shown = await ReadConfirmationAsync(browser);

		using var response = await DecideAsync(browser, shown, "cancel");
		using var afterwards = await DecideAsync(browser, shown, "delete");

		Assert.Equal("/account-deletion?problem=Cancelled", response.Headers.Location?.OriginalString);
		Assert.Equal("/account-deletion?problem=Expired", afterwards.Headers.Location?.OriginalString);
		Assert.DoesNotContain(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
	}

	/// <summary>
	/// A post without the antiforgery token of the page is refused and deletes nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_WithoutAntiforgery_IsRefused()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);
		using var forged = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal) { ["decision"] = "delete" });

		using var response = await browser.PostAsync(Relative("/account-deletion/delete"), forged);

		Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
		Assert.DoesNotContain(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
	}

	/// <summary>
	/// After five minutes the confirmation is worth nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Delete_AfterFiveMinutes_MakesNoCall()
	{
		using var host = CreateHost();
		var clock = new ShiftedClock();
		using var later = host.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(clock)));
		using var browser = later.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://admin.veyra.test"), AllowAutoRedirect = false });
		using var callback = await SignInToDeleteAsync(host, browser);
		var shown = await ReadConfirmationAsync(browser);
		clock.Shift = TimeSpan.FromMinutes(5) + TimeSpan.FromSeconds(1);

		using var response = await DecideAsync(browser, shown, "delete");

		Assert.Equal("/account-deletion?problem=Expired", response.Headers.Location?.OriginalString);
		Assert.DoesNotContain(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
	}

	/// <summary>
	/// A deletion that the API does not confirm is never shown as done.
	/// </summary>
	/// <param name="status">The answer of the API.</param>
	/// <param name="problem">The reason the page is given.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(HttpStatusCode.Unauthorized, "Expired")]
	[InlineData(HttpStatusCode.Conflict, "Unconfirmed")]
	[InlineData(HttpStatusCode.TooManyRequests, "Unconfirmed")]
	[InlineData(HttpStatusCode.InternalServerError, "Unconfirmed")]
	public async Task Delete_NotConfirmedByTheApi_SaysSo(HttpStatusCode status, string problem)
	{
		using var host = CreateHost();
		host.Api.Answer($"POST {DeletionCall}", new { title = "Refused" }, status);
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);

		using var response = await DecideAsync(browser, await ReadConfirmationAsync(browser), "delete");

		Assert.Equal($"/account-deletion?problem={problem}", response.Headers.Location?.OriginalString);
		Assert.Single(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
	}
	#endregion

	#region Attempt Tests
	/// <summary>
	/// A page that showed an earlier account can neither delete nor cancel after a later sign-in, also when the browser
	/// kept it for its Back button. The later attempt stays usable.
	/// </summary>
	/// <param name="decision">The button of the older page.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("delete")]
	[InlineData("cancel")]
	public async Task Decide_FromTheFormOfAnEarlierSignIn_IsRefusedAndKeepsTheLaterOne(string decision)
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var first = await SignInToDeleteAsync(host, browser);
		var earlier = await ReadConfirmationAsync(browser);
		host.Google.Email = "second@example.test";
		using var second = await SignInToDeleteAsync(host, browser);
		var later = await ReadConfirmationAsync(browser);

		using var refused = await DecideAsync(browser, earlier, decision);

		Assert.NotEqual(earlier.Attempt, later.Attempt, StringComparer.Ordinal);
		Assert.Equal("/account-deletion?problem=Replaced", refused.Headers.Location?.OriginalString);
		Assert.DoesNotContain(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
		using var accepted = await DecideAsync(browser, later, "delete");
		Assert.Equal("/account-deletion/done", accepted.Headers.Location?.OriginalString);
	}

	/// <summary>
	/// A form that names no attempt is refused without ending the attempt.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Decide_WithoutAnAttemptIdentifier_IsRefused()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);
		var shown = await ReadConfirmationAsync(browser);

		using var refused = await DecideAsync(browser, shown with { Attempt = null }, "delete");

		Assert.Equal("/account-deletion?problem=Replaced", refused.Headers.Location?.OriginalString);
		Assert.DoesNotContain(host.Api.Calls, call => string.Equals(call.Path, DeletionCall, StringComparison.Ordinal));
		using var accepted = await DecideAsync(browser, shown, "delete");
		Assert.Equal("/account-deletion/done", accepted.Headers.Location?.OriginalString);
	}

	/// <summary>
	/// A second post that leaves before the first is answered, as a double click does, gets the outcome of the one
	/// deletion, also when it asks to cancel what is already on its way.
	/// </summary>
	/// <param name="secondDecision">The button of the second post.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("delete")]
	[InlineData("cancel")]
	public async Task Decide_WhileTheDeletionRuns_DeletesOnceAndBothEndAtDone(string secondDecision)
	{
		using var host = CreateHost();
		var reached = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var deletions = 0;
		host.Api.Answer($"POST {DeletionCall}", async _ =>
		{
			// As the API does, the fake accepts the challenge once.
			var status = Interlocked.Increment(ref deletions) == 1 ? HttpStatusCode.NoContent : HttpStatusCode.Unauthorized;
			reached.TrySetResult();
			await release.Task.ConfigureAwait(false);
			return new HttpResponseMessage(status);
		});
		using var browser = host.CreateBrowser();
		using var callback = await SignInToDeleteAsync(host, browser);
		var shown = await ReadConfirmationAsync(browser);

		var first = DecideAsync(browser, shown, "delete");
		await reached.Task;
		var second = DecideAsync(browser, shown, secondDecision);
		release.SetResult();
		using var firstResponse = await first;
		using var secondResponse = await second;

		Assert.Equal("/account-deletion/done", firstResponse.Headers.Location?.OriginalString);
		Assert.Equal("/account-deletion/done", secondResponse.Headers.Location?.OriginalString);
		Assert.Equal(1, deletions);
	}

	/// <summary>
	/// Starting deletions until they are limited does not stop staff from signing in.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Start_OverTheDeletionLimit_LeavesTheStaffSignInOpen()
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		for (var start = 0; start < 10; start++)
		{
			using var allowed = await browser.GetAsync(Relative("/account-deletion/start"));
			Assert.Equal(HttpStatusCode.Redirect, allowed.StatusCode);
		}

		using var limited = await browser.GetAsync(Relative("/account-deletion/start"));
		using var signIn = await browser.GetAsync(Relative("/signin"));

		Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
		Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);
	}
	#endregion

	#region Language Tests
	/// <summary>
	/// The deletion pages follow the language of the browser, with English for any other.
	/// </summary>
	/// <param name="accepted">The languages the browser accepts.</param>
	/// <param name="language">The language of the document.</param>
	/// <param name="title">The title in that language.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("fr-BE,fr;q=0.9,en;q=0.8", "fr", "Supprimer votre compte Veyra")]
	[InlineData("nl-BE", "nl", "Uw Veyra-account verwijderen")]
	[InlineData("de-DE", "en", "Delete your Veyra account")]
	public async Task Page_FollowsTheLanguageOfTheBrowser(string accepted, string language, string title)
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();
		browser.DefaultRequestHeaders.Add("Accept-Language", accepted);

		var page = await browser.GetStringAsync(Relative("/account-deletion"));
		var other = await browser.GetStringAsync(Relative("/signed-out"));

		Assert.Contains($"<html lang=\"{language}\">", page, StringComparison.Ordinal);
		Assert.Contains($"<h1>{title}</h1>", page, StringComparison.Ordinal);
		Assert.Contains("href=\"/account-deletion/start\"", page, StringComparison.Ordinal);
		Assert.Contains("<html lang=\"en\">", other, StringComparison.Ordinal);
	}

	/// <summary>
	/// Only the reasons that the host knows are shown; other text in the address is ignored.
	/// </summary>
	/// <param name="problem">The value in the address.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData("None")]
	[InlineData("17")]
	[InlineData("%3Cb%3Ehello")]
	public async Task Page_WithAnUnknownProblem_ShowsNoNotice(string problem)
	{
		using var host = CreateHost();
		using var browser = host.CreateBrowser();

		var page = await browser.GetStringAsync(Relative($"/account-deletion?problem={problem}"));

		Assert.DoesNotContain("public-notice", page, StringComparison.Ordinal);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the antiforgery token of a form.
	/// </summary>
	/// <returns>The pattern.</returns>
	[GeneratedRegex("name=\"__RequestVerificationToken\" value=\"(?<token>[^\"]+)\"", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
	private static partial Regex AntiforgeryToken();

	/// <summary>
	/// Builds a local address.
	/// </summary>
	/// <param name="path">The path.</param>
	/// <returns>The address.</returns>
	private static Uri Relative(string path) => new(path, UriKind.Relative);

	/// <summary>
	/// Starts a published host whose API deletes, and signs staff in.
	/// </summary>
	/// <returns>The host.</returns>
	private static WebFactory CreateHost()
	{
		var host = WebFactory.Production();
		var expires = DateTimeOffset.UtcNow.AddMinutes(10);
		host.Api.Answer($"POST {DeletionCall}/challenges", new SignInChallenge(Challenge, expires));
		host.Api.Answer($"POST {DeletionCall}", _ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)));
		host.Api.Answer("POST api/v1/sessions/challenges", new SignInChallenge("api-issued-sign-in-nonce", expires));
		host.Api.Answer("POST api/v1/sessions", new SessionTokens("staff-access", expires, "staff-refresh"));
		host.Api.Answer("GET api/v1/admin/audit", Samples.Page<AuditEntryView>());
		return host;
	}

	/// <summary>
	/// Goes to Google and back.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <param name="browser">The browser.</param>
	/// <param name="start">The path that starts the sign-in.</param>
	/// <param name="nonce">The nonce that Google puts in the ID token.</param>
	/// <returns>The answer of the callback.</returns>
	private static async Task<HttpResponseMessage> CompleteGoogleAsync(WebFactory host, HttpClient browser, string start, string nonce)
	{
		using var challenge = await browser.GetAsync(Relative(start)).ConfigureAwait(false);
		host.Google.Nonce = nonce;
		var query = QueryHelpers.ParseQuery(challenge.Headers.Location?.Query);
		using var answer = new FormUrlEncodedContent(new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["code"] = "made-up-code",
			["state"] = query["state"].ToString(),
		});
		return await browser.PostAsync(Relative("/signin-pivot-google"), answer).ConfigureAwait(false);
	}

	/// <summary>
	/// Signs in to Google to delete an account.
	/// </summary>
	/// <param name="host">The host.</param>
	/// <param name="browser">The browser.</param>
	/// <returns>The answer of the callback.</returns>
	private static Task<HttpResponseMessage> SignInToDeleteAsync(WebFactory host, HttpClient browser) =>
		CompleteGoogleAsync(host, browser, "/account-deletion/start", Challenge);

	/// <summary>
	/// Finds the identifier of the attempt that a confirmation shows.
	/// </summary>
	/// <returns>The pattern.</returns>
	[GeneratedRegex("name=\"attempt\" value=\"(?<attempt>[^\"]+)\"", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
	private static partial Regex AttemptIdentifier();

	/// <summary>
	/// Reads the hidden fields of the confirmation as the browser holds them.
	/// </summary>
	/// <param name="browser">The browser.</param>
	/// <returns>The fields.</returns>
	private static async Task<Confirmation> ReadConfirmationAsync(HttpClient browser)
	{
		var page = await browser.GetStringAsync(Relative("/account-deletion/confirm")).ConfigureAwait(false);
		var attempt = AttemptIdentifier().Match(page);
		return new Confirmation(AntiforgeryToken().Match(page).Groups["token"].Value, attempt.Success ? attempt.Groups["attempt"].Value : null);
	}

	/// <summary>
	/// Posts the form of the confirmation.
	/// </summary>
	/// <param name="browser">The browser.</param>
	/// <param name="shown">The hidden fields of the page.</param>
	/// <param name="decision">The button.</param>
	/// <returns>The answer.</returns>
	private static async Task<HttpResponseMessage> DecideAsync(HttpClient browser, Confirmation shown, string decision)
	{
		var fields = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["__RequestVerificationToken"] = shown.Token,
			["decision"] = decision,
		};
		if (shown.Attempt is not null)
		{
			fields["attempt"] = shown.Attempt;
		}

		using var form = new FormUrlEncodedContent(fields);
		return await browser.PostAsync(Relative("/account-deletion/delete"), form).ConfigureAwait(false);
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Holds the hidden fields of a confirmation page, which a test sends back as the browser would.
	/// </summary>
	/// <param name="Token">The antiforgery token.</param>
	/// <param name="Attempt">The identifier of the attempt, when the page names one.</param>
	private sealed record Confirmation(string Token, string? Attempt);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Follows the system clock, ahead of it by what a test chooses.
	/// </summary>
	private sealed class ShiftedClock : TimeProvider
	{
		#region Properties
		/// <summary>
		/// Gets or sets how far the clock is ahead.
		/// </summary>
		public TimeSpan Shift { get; set; }
		#endregion

		#region Overrides
		/// <inheritdoc />
		public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + Shift;
		#endregion
	}
	#endregion
}
