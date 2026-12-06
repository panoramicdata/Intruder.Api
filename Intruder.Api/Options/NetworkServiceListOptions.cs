using Refit;

namespace Intruder.Api.Options;

/// <summary>Filters for attack surface services list.</summary>
public sealed record NetworkServiceListOptions : PageOptions
{
	/// <summary>Service names to filter by (exact match, e.g. `https`, `ssh`), separated by commas.</summary>
	[AliasAs("names")]
	[Query(CollectionFormat.Csv)]
	public string[]? Names { get; init; }

	/// <summary>Ports to filter by, separated by commas.</summary>
	[AliasAs("ports")]
	[Query(CollectionFormat.Csv)]
	public long[]? Ports { get; init; }

	/// <summary>Protocols to filter by, separated by commas.</summary>
	[AliasAs("protocols")]
	[Query(CollectionFormat.Csv)]
	public string[]? Protocols { get; init; }

	/// <summary>Case-insensitive search across service name and product.</summary>
	[AliasAs("search")]
	public string? Search { get; init; }

	/// <summary>Show only services whose TLS/SSL certificate expires at or after this timestamp. Use ISO 8601 format (e.g., 2024-01-15T10:30:00Z).</summary>
	[AliasAs("ssl_cert_expiry_after")]
	[Query(Format = "O")]
	public DateTimeOffset? SslCertExpiryAfter { get; init; }

	/// <summary>Show only services whose TLS/SSL certificate expires at or before this timestamp. Use ISO 8601 format (e.g., 2024-01-15T10:30:00Z).</summary>
	[AliasAs("ssl_cert_expiry_before")]
	[Query(Format = "O")]
	public DateTimeOffset? SslCertExpiryBefore { get; init; }

	/// <summary>Tag names to filter by, separated by commas.</summary>
	[AliasAs("tag_names")]
	[Query(CollectionFormat.Csv)]
	public string[]? TagNames { get; init; }

	/// <summary>Target IDs to filter by, separated by commas.</summary>
	[AliasAs("target_ids")]
	[Query(CollectionFormat.Csv)]
	public long[]? TargetIds { get; init; }
}
