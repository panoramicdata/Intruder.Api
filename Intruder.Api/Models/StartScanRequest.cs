using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>StartScanRequest from the Intruder v1 specification.</summary>
public sealed class StartScanRequest
{
	/// <summary>Target addresses to include in scan.</summary>
	[JsonPropertyName("target_addresses")]
	public List<string>? TargetAddresses { get; init; }

	/// <summary>Optional name for the scan.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Tag names to include in scan.</summary>
	[JsonPropertyName("tag_names")]
	public List<string>? TagNames { get; init; }

	/// <summary>throttled.</summary>
	[JsonPropertyName("throttled")]
	public bool? Throttled { get; init; }

	/// <summary>web ports only.</summary>
	[JsonPropertyName("web_ports_only")]
	public bool? WebPortsOnly { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
