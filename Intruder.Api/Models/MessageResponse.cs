using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Occurrence snooze response.</summary>
public sealed class MessageResponse
{
	/// <summary>Message returned by Intruder.</summary>
	[JsonPropertyName("message")]
	public required string Message { get; init; }
}
