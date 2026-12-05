using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>FixedOccurrence from the Intruder v1 specification.</summary>
public sealed class FixedOccurrence
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>occurrence id.</summary>
	[JsonPropertyName("occurrence_id")]
	public required long OccurrenceId { get; init; }

	/// <summary>display address.</summary>
	[JsonPropertyName("display_address")]
	public required string DisplayAddress { get; init; }

	/// <summary>affected host.</summary>
	[JsonPropertyName("affected_host")]
	public required string AffectedHost { get; init; }

	/// <summary>affected port.</summary>
	[JsonPropertyName("affected_port")]
	public required long AffectedPort { get; init; }

	/// <summary>cvss score.</summary>
	[JsonPropertyName("cvss_score")]
	public required double CvssScore { get; init; }

	/// <summary>description.</summary>
	[JsonPropertyName("description")]
	public required string Description { get; init; }

	/// <summary>due date.</summary>
	[JsonPropertyName("due_date")]
	public required DateOnly DueDate { get; init; }

	/// <summary>exploit likelihood.</summary>
	[JsonPropertyName("exploit_likelihood")]
	public required string? ExploitLikelihood { get; init; }

	/// <summary>extra info.</summary>
	[JsonPropertyName("extra_info")]
	public required Dictionary<string, string>? ExtraInfo { get; init; }

	/// <summary>first seen at.</summary>
	[JsonPropertyName("first_seen_at")]
	public required DateTimeOffset FirstSeenAt { get; init; }

	/// <summary>host state.</summary>
	[JsonPropertyName("host_state")]
	public required string HostState { get; init; }

	/// <summary>remediated at.</summary>
	[JsonPropertyName("remediated_at")]
	public required DateTimeOffset RemediatedAt { get; init; }

	/// <summary>remediation.</summary>
	[JsonPropertyName("remediation")]
	public required string Remediation { get; init; }

	/// <summary>severity.</summary>
	[JsonPropertyName("severity")]
	public required string Severity { get; init; }

	/// <summary>tags.</summary>
	[JsonPropertyName("tags")]
	public required List<string> Tags { get; init; }

	/// <summary>Date and time this target was last scanned.</summary>
	[JsonPropertyName("target_last_scanned_at")]
	public required DateTimeOffset? TargetLastScannedAt { get; init; }

	/// <summary>title.</summary>
	[JsonPropertyName("title")]
	public required string Title { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
