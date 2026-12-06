using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>ErrorDetail from the Intruder v1 specification.</summary>
public sealed class ErrorDetail
{
	/// <summary>detail.</summary>
	[JsonPropertyName("detail")]
	public required string Detail { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
