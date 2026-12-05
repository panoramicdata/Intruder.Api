using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Observed external network services.</summary>
public interface IAttackSurface
{
	/// <summary>Lists detected network services with filters.</summary>
	[Get("/attack-surface/services/")]
	Task<PaginatedResponse<NetworkService>> ListServicesAsync([Query] NetworkServiceListOptions options, CancellationToken cancellationToken);
}
