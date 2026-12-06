using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Scan schedule creation or update result.</summary>
public sealed class NoticeResponse
{
	/// <summary>ID of the created schedule; absent on updates.</summary>
	[JsonPropertyName("id")]
	public long? Id { get; init; }

	/// <summary>Notice returned by Intruder.</summary>
	[JsonPropertyName("notice")]
	public required string Notice { get; init; }
}
