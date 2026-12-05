using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>ValidationError from the Intruder v1 specification.</summary>
public sealed class ValidationError
{
	/// <summary>non field errors.</summary>
	[JsonPropertyName("non_field_errors")]
	public List<string>? NonFieldErrors { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
