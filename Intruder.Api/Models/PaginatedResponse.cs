using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>A limit/offset page. Next and previous links are metadata, not authenticated destinations.</summary>
/// <typeparam name="T">The result type.</typeparam>
public sealed class PaginatedResponse<T>
{
	/// <summary>Total matching records at the time of the response.</summary>
	[JsonPropertyName("count")]
	public required long Count { get; init; }

	/// <summary>Link to the next page, or null.</summary>
	[JsonPropertyName("next")]
	public string? Next { get; init; }

	/// <summary>Link to the previous page, or null.</summary>
	[JsonPropertyName("previous")]
	public string? Previous { get; init; }

	/// <summary>Records returned in this page.</summary>
	[JsonPropertyName("results")]
	public required List<T> Results { get; init; }
}
