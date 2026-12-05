using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Target inventory and management.</summary>
public interface ITargets
{
	/// <summary>Lists targets with filters.</summary>
	[Get("/targets/")]
	Task<PaginatedResponse<Target>> ListAsync([Query] TargetListOptions options, CancellationToken cancellationToken);

	/// <summary>Adds a target.</summary>
	[Post("/targets/")]
	Task<Target> AddAsync([Body] TargetCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Adds targets or CIDR ranges. 201 returns targets; 202 returns an acceptance detail.</summary>
	[Post("/targets/bulk/")]
	Task<ApiResponse<BulkTargetResponse>> AddBulkAsync([Body] BulkTargetRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a target.</summary>
	[Delete("/targets/{id}/")]
	Task DeleteAsync(long id, CancellationToken cancellationToken);

	/// <summary>Adds a tag to a target.</summary>
	[Post("/targets/{targetId}/tags/")]
	Task<Tag> AddTagAsync(long targetId, [Body] TagsRequest request, CancellationToken cancellationToken);

	/// <summary>Removes a tag from a target.</summary>
	[Delete("/targets/{targetId}/tags/{name}/")]
	Task DeleteTagAsync(long targetId, string name, CancellationToken cancellationToken);
}
