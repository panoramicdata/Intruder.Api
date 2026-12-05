using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>ScanSchedule from the Intruder v1 specification.</summary>
public sealed class ScanSchedule
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>name.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>schedule period.</summary>
	[JsonPropertyName("schedule_period")]
	public required string SchedulePeriod { get; init; }

	/// <summary>scan all targets.</summary>
	[JsonPropertyName("scan_all_targets")]
	public required bool ScanAllTargets { get; init; }

	/// <summary>first scan time.</summary>
	[JsonPropertyName("first_scan_time")]
	public required DateTimeOffset? FirstScanTime { get; init; }

	/// <summary>next scan date.</summary>
	[JsonPropertyName("next_scan_date")]
	public required DateTimeOffset NextScanDate { get; init; }

	/// <summary>status.</summary>
	[JsonPropertyName("status")]
	public required string Status { get; init; }

	/// <summary>throttled.</summary>
	[JsonPropertyName("throttled")]
	public required bool Throttled { get; init; }

	/// <summary>web ports only.</summary>
	[JsonPropertyName("web_ports_only")]
	public required bool WebPortsOnly { get; init; }

	/// <summary>latest scan id.</summary>
	[JsonPropertyName("latest_scan_id")]
	public required long? LatestScanId { get; init; }

	/// <summary>latest scan status.</summary>
	[JsonPropertyName("latest_scan_status")]
	public required string? LatestScanStatus { get; init; }

	/// <summary>last scan start time.</summary>
	[JsonPropertyName("last_scan_start_time")]
	public required DateTimeOffset? LastScanStartTime { get; init; }

	/// <summary>last scan end time.</summary>
	[JsonPropertyName("last_scan_end_time")]
	public required DateTimeOffset? LastScanEndTime { get; init; }

	/// <summary>targets.</summary>
	[JsonPropertyName("targets")]
	public required List<long> Targets { get; init; }

	/// <summary>target tags.</summary>
	[JsonPropertyName("target_tags")]
	public required List<string> TargetTags { get; init; }

	/// <summary>upload to drata.</summary>
	[JsonPropertyName("upload_to_drata")]
	public required bool UploadToDrata { get; init; }

	/// <summary>upload to vanta.</summary>
	[JsonPropertyName("upload_to_vanta")]
	public required bool UploadToVanta { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
