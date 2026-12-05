using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>ScanSummary from the Intruder v1 specification.</summary>
public sealed class ScanSummary
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>Name of the scan.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>status.</summary>
	[JsonPropertyName("status")]
	public required string Status { get; init; }

	/// <summary>created at.</summary>
	[JsonPropertyName("created_at")]
	public required DateTimeOffset CreatedAt { get; init; }

	/// <summary>scan type.</summary>
	[JsonPropertyName("scan_type")]
	public required string ScanType { get; init; }

	/// <summary>schedule period.</summary>
	[JsonPropertyName("schedule_period")]
	public required string SchedulePeriod { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
