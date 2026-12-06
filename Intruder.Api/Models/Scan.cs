using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Scan from the Intruder v1 specification.</summary>
public sealed class Scan
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>status.</summary>
	[JsonPropertyName("status")]
	public required string Status { get; init; }

	/// <summary>created at.</summary>
	[JsonPropertyName("created_at")]
	public required DateTimeOffset CreatedAt { get; init; }

	/// <summary>Name of the scan.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>Target addresses to include in scan.</summary>
	[JsonPropertyName("target_addresses")]
	public List<string>? TargetAddresses { get; init; }

	/// <summary>scan type.</summary>
	[JsonPropertyName("scan_type")]
	public required string ScanType { get; init; }

	/// <summary>throttled.</summary>
	[JsonPropertyName("throttled")]
	public bool? Throttled { get; init; }

	/// <summary>web ports only.</summary>
	[JsonPropertyName("web_ports_only")]
	public bool? WebPortsOnly { get; init; }

	/// <summary>schedule period.</summary>
	[JsonPropertyName("schedule_period")]
	public required string SchedulePeriod { get; init; }

	/// <summary>start time.</summary>
	[JsonPropertyName("start_time")]
	public required DateTimeOffset? StartTime { get; init; }

	/// <summary>completed time.</summary>
	[JsonPropertyName("completed_time")]
	public required DateTimeOffset? CompletedTime { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
