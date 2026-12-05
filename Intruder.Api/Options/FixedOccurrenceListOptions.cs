using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for occurrences fixed list.</summary>
public sealed record FixedOccurrenceListOptions : PageOptions
{
	/// <summary>Set to `true` to exclude occurrences on deleted targets. Defaults to `false`.</summary>
	[AliasAs("exclude_deleted_targets")]
	public bool? ExcludeDeletedTargets { get; init; }

	/// <summary>Show only occurrences fixed after this timestamp. Use ISO 8601 format (e.g., 2024-01-15T10:30:00Z).</summary>
	[AliasAs("remediated_after")]
	[Query(Format = "O")]
	public DateTimeOffset? RemediatedAfter { get; init; }

	/// <summary>Show only occurrences fixed before this timestamp. Use ISO 8601 format (e.g., 2024-01-15T10:30:00Z).</summary>
	[AliasAs("remediated_before")]
	[Query(Format = "O")]
	public DateTimeOffset? RemediatedBefore { get; init; }

	/// <summary>Severity to filter by. The choices are `low`, `medium`, `high` and `critical`.  * `low` - LOW * `medium` - MEDIUM * `high` - HIGH * `critical` - CRITICAL</summary>
	[AliasAs("severity")]
	public string? Severity { get; init; }

	/// <summary>Tag names to filter by, separated by commas.</summary>
	[AliasAs("tag_names")]
	[Query(CollectionFormat.Csv)]
	public string[]? TagNames { get; init; }

	/// <summary>Target addresses to filter by, separated by commas.</summary>
	[AliasAs("target_addresses")]
	[Query(CollectionFormat.Csv)]
	public string[]? TargetAddresses { get; init; }
}
