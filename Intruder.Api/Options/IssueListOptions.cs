using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for issues list.</summary>
public sealed record IssueListOptions : PageOptions
{
	/// <summary>Set to `true` to exclude issues found only on deleted targets (i.e. issues with at least one occurrence on a non-deleted target are shown). Defaults to `false`.</summary>
	[AliasAs("exclude_deleted_targets")]
	public bool? ExcludeDeletedTargets { get; init; }

	/// <summary>Issue IDs to filter by, separated by commas.</summary>
	[AliasAs("issue_ids")]
	[Query(CollectionFormat.Csv)]
	public long[]? IssueIds { get; init; }

	/// <summary>Severity to filter by. The choices are `low`, `medium`, `high` and `critical`.  * `low` - LOW * `medium` - MEDIUM * `high` - HIGH * `critical` - CRITICAL</summary>
	[AliasAs("severity")]
	public string? Severity { get; init; }

	/// <summary>Show only issues that have new occurrences since this timestamp. Use ISO 8601 format (e.g., 2024-01-15T10:30:00Z).</summary>
	[AliasAs("since")]
	[Query(Format = "O")]
	public DateTimeOffset? Since { get; init; }

	/// <summary>Set to `true` to show snoozed issues. Set to `false` to show issues that are not snoozed.</summary>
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

	/// <summary>Exploit likelihood to filter by. The choices are `known`, `very_likely`, `likely`, `unlikely`, `rare` and `unknown`. `unknown` matches issues with no EPSS score, whose `exploit_likelihood` is returned as `null`.  * `rare` - RARE * `unlikely` - UNLIKELY * `likely` - LIKELY * `very_likely` - VERY_LIKELY * `known` - KNOWN * `unknown` - UNKNOWN</summary>
	[AliasAs("exploit_likelihood")]
	public string? ExploitLikelihood { get; init; }

	/// <summary>Vulnerability category names to filter by, separated by commas, e.g. `Attack Surface Reduction`.</summary>
	[AliasAs("vulnerability_categories")]
	[Query(CollectionFormat.Csv)]
	public string[]? VulnerabilityCategories { get; init; }
}
