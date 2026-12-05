using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>ScanScheduleResponse from the Intruder v1 specification.</summary>
public sealed class ScanScheduleResponse
{
	/// <summary>count.</summary>
	[JsonPropertyName("count")]
	public required long Count { get; init; }

	/// <summary>results.</summary>
	[JsonPropertyName("results")]
	public required List<ScanSchedule> Results { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
