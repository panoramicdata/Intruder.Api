using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>CreateCommentRequest from the Intruder v1 specification.</summary>
public sealed class CreateCommentRequest
{
	/// <summary>Comment body as plaintext.</summary>
	[JsonPropertyName("content")]
	public required string Content { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
