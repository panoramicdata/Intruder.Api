using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Health from the Intruder v1 specification.</summary>
public sealed class Health
{
	/// <summary>API health status  * `All is good!` - All is good!</summary>
	[JsonPropertyName("status")]
	public required string Status { get; init; }

	/// <summary>Authenticated user email</summary>
	[JsonPropertyName("authenticated_as")]
	public required string AuthenticatedAs { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
