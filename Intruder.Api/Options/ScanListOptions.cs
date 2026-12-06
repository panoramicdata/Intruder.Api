using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for scans list.</summary>
public sealed record ScanListOptions : PageOptions
{
	/// <summary>* `assessment_schedule` - ASSESSMENT_SCHEDULE * `new_service` - NEW_SERVICE * `cloudbot_new_target` - CLOUDBOT_NEW_TARGET * `rapid_remediation` - RAPID_REMEDIATION * `advisory` - ADVISORY * `cloud_security` - CLOUD_SECURITY * `container_image` - CONTAINER_IMAGE</summary>
	[AliasAs("scan_type")]
	public string? ScanType { get; init; }

	/// <summary>* `monthly` - MONTHLY * `daily` - DAILY * `one_off` - ONE_OFF * `weekly` - WEEKLY * `quarterly` - QUARTERLY</summary>
	[AliasAs("schedule_period")]
	public string? SchedulePeriod { get; init; }

	/// <summary>Status to filter by. Valid choices are `in_progress`, `completed`, `cancelled`, `cancelled_no_active_targets` and `analysing_results`. Deprecated aliases: `0` (`completed`) and `8` (`cancelled`).  * `in_progress` - IN_PROGRESS * `completed` - COMPLETED * `cancelled` - CANCELLED * `cancelled_no_active_targets` - CANCELLED_NO_ACTIVE_TARGETS * `cancelled_no_valid_targets` - CANCELLED_NO_VALID_TARGETS * `analysing_results` - ANALYSING_RESULTS * `0` - COMPLETED * `8` - CANCELLED</summary>
	[AliasAs("status")]
	public string? Status { get; init; }

	/// <summary>Tag names to filter by, separated by commas. Returns scans that ran against at least one target carrying any of these tags.</summary>
	[AliasAs("tag_names")]
	[Query(CollectionFormat.Csv)]
	public string[]? TagNames { get; init; }
}
