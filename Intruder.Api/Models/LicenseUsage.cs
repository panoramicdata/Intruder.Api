using System.Text.Json;
using System.Text.Json.Serialization;

namespace Intruder.Api.Models;

/// <summary>LicenseUsage from the Intruder v1 specification.</summary>
public sealed class LicenseUsage
{
	/// <summary>total infrastructure licenses.</summary>
	[JsonPropertyName("total_infrastructure_licenses")]
	public required long TotalInfrastructureLicenses { get; init; }

	/// <summary>available infrastructure licenses.</summary>
	[JsonPropertyName("available_infrastructure_licenses")]
	public required long AvailableInfrastructureLicenses { get; init; }

	/// <summary>consumed infrastructure licenses.</summary>
	[JsonPropertyName("consumed_infrastructure_licenses")]
	public required long ConsumedInfrastructureLicenses { get; init; }

	/// <summary>total application licenses.</summary>
	[JsonPropertyName("total_application_licenses")]
	public required long TotalApplicationLicenses { get; init; }

	/// <summary>available application licenses.</summary>
	[JsonPropertyName("available_application_licenses")]
	public required long AvailableApplicationLicenses { get; init; }

	/// <summary>consumed application licenses.</summary>
	[JsonPropertyName("consumed_application_licenses")]
	public required long ConsumedApplicationLicenses { get; init; }

	/// <summary>Fields added by future API versions.</summary>
	[JsonExtensionData]
	public Dictionary<string, JsonElement>? AdditionalData { get; init; }
}
