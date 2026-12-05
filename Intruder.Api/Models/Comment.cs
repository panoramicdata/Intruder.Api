using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Comment from the Intruder v1 specification.</summary>
public sealed class Comment
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>content.</summary>
	[JsonPropertyName("content")]
	public required string Content { get; init; }

	/// <summary>commenter type.</summary>
	[JsonPropertyName("commenter_type")]
	public required string CommenterType { get; init; }

	/// <summary>user.</summary>
	[JsonPropertyName("user")]
	public required string? User { get; init; }

	/// <summary>created at.</summary>
	[JsonPropertyName("created_at")]
	public required DateTimeOffset CreatedAt { get; init; }

	/// <summary>edited at.</summary>
	[JsonPropertyName("edited_at")]
	public required DateTimeOffset? EditedAt { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
