using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Scan schedules. The list endpoint is not paginated.</summary>
public interface IScanSchedules
{
	/// <summary>Returns schedules in a count/results envelope without next/previous links.</summary>
	[Get("/scans/schedules/")]
	Task<ScanScheduleResponse> ListAsync([Query] ScanScheduleListOptions options, CancellationToken cancellationToken);

	/// <summary>Creates a schedule.</summary>
	[Post("/scans/schedules/")]
	Task<NoticeResponse> CreateAsync([Body] CreateScanScheduleRequest request, CancellationToken cancellationToken);

	/// <summary>Updates only the supplied schedule fields.</summary>
	[Patch("/scans/schedules/{id}/")]
	Task<NoticeResponse> UpdateAsync(long id, [Body] UpdateScanScheduleRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a schedule.</summary>
	[Delete("/scans/schedules/{id}/")]
	Task DeleteAsync(long id, CancellationToken cancellationToken);
}
