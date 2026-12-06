using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Scans and their execution dates and status.</summary>
public interface IScans
{
	/// <summary>Lists scans, newest first.</summary>
	[Get("/scans/")]
	Task<PaginatedResponse<ScanSummary>> ListAsync([Query] ScanListOptions options, CancellationToken cancellationToken);

	/// <summary>Retrieves a scan, including start and completion timestamps.</summary>
	[Get("/scans/{id}/")]
	Task<Scan> GetAsync(long id, CancellationToken cancellationToken);

	/// <summary>Starts a scan. An empty request scans the whole account.</summary>
	[Post("/scans/")]
	Task<Scan> StartAsync([Body] StartScanRequest request, CancellationToken cancellationToken);

	/// <summary>Cancels a scan.</summary>
	[Post("/scans/{id}/cancel/")]
	Task<string> CancelAsync(long id, CancellationToken cancellationToken);
}
