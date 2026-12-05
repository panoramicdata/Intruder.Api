using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Infrastructure and application license usage.</summary>
public interface ILicenses
{
	/// <summary>Lists license usage.</summary>
	[Get("/licenses/")]
	Task<PaginatedResponse<LicenseUsage>> ListAsync([Query] PageOptions options, CancellationToken cancellationToken);
}
