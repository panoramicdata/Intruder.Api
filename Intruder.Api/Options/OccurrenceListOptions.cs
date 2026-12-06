using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for issues occurrences list.</summary>
public sealed record OccurrenceListOptions : PageOptions
{
	/// <summary>Set to `true` to exclude occurrences on deleted targets. Defaults to `false`.</summary>
	[AliasAs("exclude_deleted_targets")]
	public bool? ExcludeDeletedTargets { get; init; }

	/// <summary>Show only occurrences first seen since this timestamp. Use ISO 8601 format (e.g., 2024-01-15T10:30:00Z).</summary>
	[AliasAs("since")]
	[Query(Format = "O")]
	public DateTimeOffset? Since { get; init; }

	/// <summary>Set to `true` to show snoozed occurrences. Set to `false` to show occurrences that are not snoozed.</summary>
	[AliasAs("snoozed")]
	public bool? Snoozed { get; init; }

	/// <summary>Tag names to filter by, separated by commas.</summary>
	[AliasAs("tag_names")]
	[Query(CollectionFormat.Csv)]
	public string[]? TagNames { get; init; }

	/// <summary>Target addresses to filter by, separated by commas.</summary>
	[AliasAs("target_addresses")]
	[Query(CollectionFormat.Csv)]
	public string[]? TargetAddresses { get; init; }
}
