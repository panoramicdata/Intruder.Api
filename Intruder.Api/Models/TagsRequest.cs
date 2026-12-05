using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>TagsRequest from the Intruder v1 specification.</summary>
public sealed class TagsRequest
{
	/// <summary>name.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
