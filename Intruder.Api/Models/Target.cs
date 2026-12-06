using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Target from the Intruder v1 specification.</summary>
public sealed class Target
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

	/// <summary>IP address the target resolved to when last scanned.</summary>
	[JsonPropertyName("ip_address")]
	public required string? IpAddress { get; init; }

	/// <summary>Hostnames detected for the target when last scanned.</summary>
	[JsonPropertyName("hostnames")]
	public required List<string> Hostnames { get; init; }

	/// <summary>has api schemas.</summary>
	[JsonPropertyName("has_api_schemas")]
	public required bool HasApiSchemas { get; init; }

	/// <summary>has authentications.</summary>
	[JsonPropertyName("has_authentications")]
	public required bool HasAuthentications { get; init; }

	/// <summary>Date and time this target was last scanned.</summary>
	[JsonPropertyName("last_scanned")]
	public required DateTimeOffset? LastScanned { get; init; }

	/// <summary>license type.</summary>
	[JsonPropertyName("license_type")]
	public required string? LicenseType { get; init; }

	/// <summary>The WAF provider detected on this target, or null if none detected.</summary>
	[JsonPropertyName("waf_provider")]
	public required string? WafProvider { get; init; }

	/// <summary>Whether a WAF is blocking scans on this target, or null if not applicable.</summary>
	[JsonPropertyName("waf_interference")]
	public required bool? WafInterference { get; init; }

	/// <summary>tags.</summary>
	[JsonPropertyName("tags")]
	public required List<string?> Tags { get; init; }

	/// <summary>target status.</summary>
	[JsonPropertyName("target_status")]
	public required string TargetStatus { get; init; }

	/// <summary>target type.</summary>
	[JsonPropertyName("target_type")]
	public required string TargetType { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
