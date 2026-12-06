using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>PluginDetail from the Intruder v1 specification.</summary>
public sealed class PluginDetail
{
	/// <summary>cve.</summary>
	[JsonPropertyName("cve")]
	public required List<string> Cve { get; init; }

	/// <summary>cvss base score.</summary>
	[JsonPropertyName("cvss_base_score")]
	public required string? CvssBaseScore { get; init; }

	/// <summary>cvss3 base score.</summary>
	[JsonPropertyName("cvss3_base_score")]
	public required string? Cvss3BaseScore { get; init; }

	/// <summary>name.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
