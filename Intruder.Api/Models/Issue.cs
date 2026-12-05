using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>Issue from the Intruder v1 specification.</summary>
public sealed class Issue
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>severity.</summary>
	[JsonPropertyName("severity")]
	public required string Severity { get; init; }

	/// <summary>title.</summary>
	[JsonPropertyName("title")]
	public required string Title { get; init; }

	/// <summary>description.</summary>
	[JsonPropertyName("description")]
	public required string Description { get; init; }

	/// <summary>remediation.</summary>
	[JsonPropertyName("remediation")]
	public required string Remediation { get; init; }

	/// <summary>occurrences.</summary>
	[JsonPropertyName("occurrences")]
	public required string Occurrences { get; init; }

	/// <summary>exploit likelihood.</summary>
	[JsonPropertyName("exploit_likelihood")]
	public required string? ExploitLikelihood { get; init; }

	/// <summary>cvss score.</summary>
	[JsonPropertyName("cvss_score")]
	public required double CvssScore { get; init; }

	/// <summary>Date and time this issue was first found, i.e. the earliest `first_seen_at` across its occurrences. If the issue is fixed and later found again, this reflects when it was found again.</summary>
	[JsonPropertyName("first_seen_at")]
	public required DateTimeOffset? FirstSeenAt { get; init; }

	/// <summary>Category of the underlying vulnerability, e.g. `Attack Surface Reduction`.</summary>
	[JsonPropertyName("vulnerability_category")]
	public required string? VulnerabilityCategory { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
