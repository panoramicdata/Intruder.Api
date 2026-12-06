using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>SnoozeOccurrenceRequest from the Intruder v1 specification.</summary>
public sealed class SnoozeOccurrenceRequest
{
	/// <summary>details.</summary>
	[JsonPropertyName("details")]
	public string? Details { get; init; }

	/// <summary>duration.</summary>
	[JsonPropertyName("duration")]
	public long? Duration { get; init; }

	/// <summary>duration type.</summary>
	[JsonPropertyName("duration_type")]
	public string? DurationType { get; init; }

	/// <summary>reason.</summary>
	[JsonPropertyName("reason")]
	public string? Reason { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
