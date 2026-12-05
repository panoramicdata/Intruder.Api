using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for scans schedules list.</summary>
public sealed record ScanScheduleListOptions
{
	/// <summary>Filter to schedules that scan every target. These are never returned by tag_names, since they are not scoped to any specific tag.</summary>
	[AliasAs("scan_all_targets")]
	public bool? ScanAllTargets { get; init; }

	/// <summary>Tag names to filter by, separated by commas. Returns schedules set to scan any of these tags, or that explicitly include a target carrying any of them. Schedules that scan all targets are never returned.</summary>
	[AliasAs("tag_names")]
	[Query(CollectionFormat.Csv)]
	public string[]? TagNames { get; init; }
}
