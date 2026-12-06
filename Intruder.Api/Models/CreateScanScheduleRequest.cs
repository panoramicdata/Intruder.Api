using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>CreateScanScheduleRequest from the Intruder v1 specification.</summary>
public sealed class CreateScanScheduleRequest
{
	/// <summary>name.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>First scan time. Must be in the future and on the hour. Example: 2026-02-23T03:00:00.000Z not 2026-02-23T12:34:56.789Z</summary>
	[JsonPropertyName("first_scan_time")]
	public required DateTimeOffset FirstScanTime { get; init; }

	/// <summary>Scan frequency. One of: monthly, daily, weekly, quarterly.  * `monthly` - monthly * `daily` - daily * `weekly` - weekly * `quarterly` - quarterly</summary>
	[JsonPropertyName("scan_frequency")]
	public required string ScanFrequency { get; init; }

	/// <summary>Tag names to include in scan.</summary>
	[JsonPropertyName("tags")]
	public List<string>? Tags { get; init; }

	/// <summary>Target IDs to include in scan.</summary>
	[JsonPropertyName("targets")]
	public List<long>? Targets { get; init; }

	/// <summary>throttled.</summary>
	[JsonPropertyName("throttled")]
	public bool? Throttled { get; init; }

	/// <summary>web ports only.</summary>
	[JsonPropertyName("web_ports_only")]
	public bool? WebPortsOnly { get; init; }

	/// <summary>upload to drata.</summary>
	[JsonPropertyName("upload_to_drata")]
	public bool? UploadToDrata { get; init; }

	/// <summary>upload to vanta.</summary>
	[JsonPropertyName("upload_to_vanta")]
	public bool? UploadToVanta { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
