namespace Veyra.Web.Features.Shared.Api;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the JSON settings of the API contract: camel case names and enums as names.
/// </summary>
public static class ApiJson
{
	#region Static Instances
	/// <summary>
	/// The settings of requests and answers.
	/// </summary>
	public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
	#endregion
}
