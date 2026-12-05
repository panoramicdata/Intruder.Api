using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for targets list.</summary>
public sealed record TargetListOptions : PageOptions
{
	/// <summary>Target address to filter by (matches address or display address).</summary>
	[AliasAs("address")]
	public string? Address { get; init; }

	/// <summary>Filter targets by last scanned date.</summary>
	[AliasAs("last_scanned_after")]
	[Query(Format = "yyyy-MM-dd")]
	public DateOnly? LastScannedAfter { get; init; }

	/// <summary>Filter targets by last scanned date.</summary>
	[AliasAs("last_scanned_before")]
	[Query(Format = "yyyy-MM-dd")]
	public DateOnly? LastScannedBefore { get; init; }

	/// <summary>Order targets by last scanned date. Prefix with `-` to reverse. Unscanned targets are listed first when ascending and last when descending.  * `last_scanned` - Last scanned * `-last_scanned` - Last scanned (descending)</summary>
	[AliasAs("ordering")]
	[Query(CollectionFormat.Csv)]
	public string[]? Ordering { get; init; }

	/// <summary>Tag names to filter by, separated by commas.</summary>
	[AliasAs("tag_names")]
	[Query(CollectionFormat.Csv)]
	public string[]? TagNames { get; init; }

	/// <summary>* `live` - LIVE * `license_exceeded` - LICENSE_EXCEEDED * `unscanned` - UNSCANNED * `unresponsive` - UNRESPONSIVE * `agent_uninstalled` - AGENT_UNINSTALLED</summary>
	[AliasAs("target_status")]
	public string? TargetStatus { get; init; }

	/// <summary>* `external` - EXTERNAL * `internal` - INTERNAL * `cloud` - CLOUD * `container_image` - CONTAINER_IMAGE</summary>
	[AliasAs("target_type")]
	public string? TargetType { get; init; }

	/// <summary>Filter targets by whether WAF interference has been detected.</summary>
	[AliasAs("waf_interference")]
	public bool? WafInterference { get; init; }
}
