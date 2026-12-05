using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>TargetCreateRequest from the Intruder v1 specification.</summary>
public sealed class TargetCreateRequest
{
	/// <summary>address.</summary>
	[JsonPropertyName("address")]
	public required string Address { get; init; }

	/// <summary>tags.</summary>
	[JsonPropertyName("tags")]
	public List<string>? Tags { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
