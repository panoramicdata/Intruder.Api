using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>NetworkService from the Intruder v1 specification.</summary>
public sealed class NetworkService
{
	/// <summary>id.</summary>
	[JsonPropertyName("id")]
	public required long Id { get; init; }

	/// <summary>ID of the target the service was detected on.</summary>
	[JsonPropertyName("target_id")]
	public required long TargetId { get; init; }

	/// <summary>port.</summary>
	[JsonPropertyName("port")]
	public required long Port { get; init; }

	/// <summary>protocol.</summary>
	[JsonPropertyName("protocol")]
	public required string Protocol { get; init; }

	/// <summary>Service name detected on the port (e.g. `https`).</summary>
	[JsonPropertyName("name")]
	public required string? Name { get; init; }

	/// <summary>Product detected on the port (e.g. `nginx`).</summary>
	[JsonPropertyName("product")]
	public required string? Product { get; init; }

	/// <summary>Product version detected on the port.</summary>
	[JsonPropertyName("version")]
	public required string? Version { get; init; }

	/// <summary>Extra information detected about the product on the port.</summary>
	[JsonPropertyName("extra_info")]
	public required string? ExtraInfo { get; init; }

	/// <summary>Title of the web page served on the port.</summary>
	[JsonPropertyName("http_title")]
	public required string? HttpTitle { get; init; }

	/// <summary>Expiry date of the TLS/SSL certificate served on the port.</summary>
	[JsonPropertyName("ssl_cert_expiry_date")]
	public required DateTimeOffset? SslCertExpiryDate { get; init; }

	/// <summary>The web application firewall provider detected in front of the port, `unknown provider` if one was detected but not identified, or null if none detected.</summary>
	[JsonPropertyName("waf_provider")]
	public required string? WafProvider { get; init; }

	/// <summary>Date and time the service was first observed.</summary>
	[JsonPropertyName("first_observed_at")]
	public required DateTimeOffset? FirstObservedAt { get; init; }

	/// <summary>Date and time the service was last observed.</summary>
	[JsonPropertyName("last_observed_at")]
	public required DateTimeOffset? LastObservedAt { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
