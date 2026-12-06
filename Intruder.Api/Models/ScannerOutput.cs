using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>ScannerOutput from the Intruder v1 specification.</summary>
public sealed class ScannerOutput
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>plugin.</summary>
	[JsonPropertyName("plugin")]
	public required PluginDetail Plugin { get; init; }

	/// <summary>scanner output.</summary>
	[JsonPropertyName("scanner_output")]
	public required List<string> Output { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
