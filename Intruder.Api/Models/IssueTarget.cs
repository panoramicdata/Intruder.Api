using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>IssueTarget from the Intruder v1 specification.</summary>
public sealed class IssueTarget
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>address.</summary>
	[JsonPropertyName("address")]
	public required string Address { get; init; }

	/// <summary>Human-readable address (e.g. cloud account name).</summary>
	[JsonPropertyName("display_address")]
	public required string DisplayAddress { get; init; }

	/// <summary>target type.</summary>
	[JsonPropertyName("target_type")]
	public required string TargetType { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
