using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Occurrence from the Intruder v1 specification.</summary>
public sealed class Occurrence
{
	/// <summary>ID of this occurrence instance in the current issue. This ID may change between scans if the same vulnerability is re-detected.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>target.</summary>
	[JsonPropertyName("target")]
	public required string Target { get; init; }

	/// <summary>Human-readable address (e.g. cloud account name).</summary>
	[JsonPropertyName("display_address")]
	public required string DisplayAddress { get; init; }

	/// <summary>port.</summary>
	[JsonPropertyName("port")]
	public required long? Port { get; init; }

	/// <summary>protocol.</summary>
	[JsonPropertyName("protocol")]
	public required string Protocol { get; init; }

	/// <summary>extra info.</summary>
	[JsonPropertyName("extra_info")]
	public required Dictionary<string, string>? ExtraInfo { get; init; }

	/// <summary>age.</summary>
	[JsonPropertyName("age")]
	public required string Age { get; init; }

	/// <summary>snoozed.</summary>
	[JsonPropertyName("snoozed")]
	public required bool Snoozed { get; init; }

	/// <summary>snooze reason.</summary>
	[JsonPropertyName("snooze_reason")]
	public required string? SnoozeReason { get; init; }

	/// <summary>snooze until.</summary>
	[JsonPropertyName("snooze_until")]
	public required DateOnly? SnoozeUntil { get; init; }

	/// <summary>Comment added when the occurrence was snoozed.</summary>
	[JsonPropertyName("snooze_details")]
	public required string? SnoozeDetails { get; init; }

	/// <summary>exploit likelihood.</summary>
	[JsonPropertyName("exploit_likelihood")]
	public required string? ExploitLikelihood { get; init; }

	/// <summary>cvss score.</summary>
	[JsonPropertyName("cvss_score")]
	public required double? CvssScore { get; init; }

	/// <summary>Stable ID that persists across scans. Use this ID to track the same vulnerability instance across different scans.</summary>
	[JsonPropertyName("occurrence_id")]
	public required long OccurrenceId { get; init; }

	/// <summary>first seen at.</summary>
	[JsonPropertyName("first_seen_at")]
	public required DateTimeOffset FirstSeenAt { get; init; }

	/// <summary>Date and time this target was last scanned.</summary>
	[JsonPropertyName("target_last_scanned_at")]
	public required DateTimeOffset? TargetLastScannedAt { get; init; }

	/// <summary>cves.</summary>
	[JsonPropertyName("cves")]
	public required List<string> Cves { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
