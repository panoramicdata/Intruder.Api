using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Account tags.</summary>
public interface ITags
{
	/// <summary>Lists tags.</summary>
	[Get("/tags/")]
	Task<PaginatedResponse<Tag>> ListAsync([Query] PageOptions options, CancellationToken cancellationToken);
}
