using System.Text.Json.Serialization;
using Intruder.Api.Serialization;

namespace Intruder.Api.Models;

/// <summary>Bulk add result: created targets (201) or a queued-operation detail (202).</summary>
[JsonConverter(typeof(BulkTargetResponseConverter))]
public sealed class BulkTargetResponse
{
	/// <summary>Created targets; null when the bulk operation was accepted asynchronously.</summary>
	public List<Target>? Targets { get; init; }

	/// <summary>Server detail for an accepted asynchronous operation.</summary>
	public string? Detail { get; init; }
}
