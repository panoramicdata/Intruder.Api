using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Adds addresses or CIDR ranges, using the current object-shaped bulk request.</summary>
public sealed class BulkTargetRequest
{
	/// <summary>IP addresses, hostnames, URLs or CIDR ranges to add.</summary>
	[JsonPropertyName("addresses")]
	public required List<string> Addresses { get; init; }
}
