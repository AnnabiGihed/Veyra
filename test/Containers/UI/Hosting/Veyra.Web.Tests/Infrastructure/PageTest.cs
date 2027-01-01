namespace Veyra.Web.Tests.Infrastructure;

using System.Net;
using System.Security.Claims;
using AngleSharp.Dom;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Radzen;
using Veyra.Web.Features.Authentication;
using Veyra.Web.Features.Shared.Api;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Renders a page of a signed-in staff member against the fake API.
/// </summary>
public abstract class PageTest : BunitContext
{
	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PageTest"/> class.
	/// </summary>
	protected PageTest()
	{
		JSInterop.Mode = JSRuntimeMode.Loose;
		Services.AddRadzenComponents();
		Services.AddSingleton<IHttpClientFactory>(Api);
		Services.AddScoped<ApiTransport>();
		var authorization = this.AddAuthorization();
		authorization.SetAuthorized("staff@example.test");
		authorization.SetClaims(new Claim(StaffClaims.SessionKey, "session"));
	}
	#endregion

	#region Properties
	/// <summary>
	/// Gets the fake API.
	/// </summary>
	internal FakeApi Api { get; } = new();
	#endregion

	#region Protected Methods
	/// <summary>
	/// Makes the API refuse a route with a Problem Details answer.
	/// </summary>
	/// <param name="route">The method and path.</param>
	/// <param name="code">The error code.</param>
	/// <param name="detail">The explanation.</param>
	protected void Refuse(string route, string code, string detail) =>
		Api.Answer(route, new { type = code, title = "Conflict", status = 409, detail }, HttpStatusCode.Conflict);

	/// <summary>
	/// Finds a button by its words or its label.
	/// </summary>
	/// <typeparam name="T">The type of the page.</typeparam>
	/// <param name="cut">The rendered page.</param>
	/// <param name="text">The words or the accessible name.</param>
	/// <returns>The button.</returns>
	protected static IElement Button<T>(IRenderedComponent<T> cut, string text)
		where T : Microsoft.AspNetCore.Components.IComponent =>
		cut.FindAll("button").First(button => string.Equals(button.GetAttribute("aria-label"), text, StringComparison.Ordinal)
			|| string.Equals(button.QuerySelector(".rz-button-text")?.TextContent.Trim(), text, StringComparison.Ordinal));

	/// <summary>
	/// Checks that every label of a form points at an element of the form.
	/// </summary>
	/// <typeparam name="T">The type of the page.</typeparam>
	/// <param name="cut">The rendered page.</param>
	protected static void AssertLabelsAreBound<T>(IRenderedComponent<T> cut)
		where T : Microsoft.AspNetCore.Components.IComponent
	{
		var labels = cut.FindAll("label[for]").Select(label => label.GetAttribute("for")).OfType<string>()
			.Where(target => target.Length > 0).ToArray();
		var unbound = labels.Where(target => cut.FindAll($"[id=\"{target}\"]").Count == 0).ToArray();
		foreach (var combobox in cut.FindAll("div[role=combobox]"))
		{
			var name = combobox.GetAttribute("aria-labelledby");
			Assert.False(string.IsNullOrEmpty(name), "A list of choices has no label.");
			Assert.NotEmpty(cut.FindAll($"label[id=\"{name}\"]"));
		}

		Assert.NotEmpty(labels);
		Assert.True(unbound.Length == 0, $"Labels without an input: {string.Join(", ", unbound)}");
	}
	#endregion
}
