using Intruder.Api.Models;
using Intruder.Api.Options;
using Refit;

namespace Intruder.Api.Interfaces;

/// <summary>Issues, occurrences, comments and occurrence-level snoozing.</summary>
public interface IIssues
{
	/// <summary>Lists current issues, including severity and exploit likelihood.</summary>
	[Get("/issues/")]
	Task<PaginatedResponse<Issue>> ListAsync([Query] IssueListOptions options, CancellationToken cancellationToken);

	/// <summary>Lists occurrences of an issue, including snooze state and stable occurrence IDs.</summary>
	[Get("/issues/{issueId}/occurrences/")]
	Task<PaginatedResponse<Occurrence>> ListOccurrencesAsync(long issueId, [Query] OccurrenceListOptions options, CancellationToken cancellationToken);

	/// <summary>Lists targets affected by an issue.</summary>
	[Get("/issues/{issueId}/targets/")]
	Task<PaginatedResponse<IssueTarget>> ListTargetsAsync(long issueId, [Query] PageOptions options, CancellationToken cancellationToken);

	/// <summary>Lists fixed occurrences and remediation dates.</summary>
	[Get("/occurrences/fixed/")]
	Task<PaginatedResponse<FixedOccurrence>> ListFixedOccurrencesAsync([Query] FixedOccurrenceListOptions options, CancellationToken cancellationToken);

	/// <summary>Lists scanner output for an occurrence.</summary>
	[Get("/issues/{issueId}/occurrences/{occurrenceId}/scanner_output/")]
	Task<PaginatedResponse<ScannerOutput>> ListScannerOutputAsync(long issueId, long occurrenceId, [Query] PageOptions options, CancellationToken cancellationToken);

	/// <summary>Lists occurrence comments, newest first.</summary>
	[Get("/issues/{issueId}/occurrences/{occurrenceId}/comments/")]
	Task<PaginatedResponse<Comment>> ListCommentsAsync(long issueId, long occurrenceId, [Query] PageOptions options, CancellationToken cancellationToken);

	/// <summary>Adds an occurrence comment.</summary>
	[Post("/issues/{issueId}/occurrences/{occurrenceId}/comments/")]
	Task<Comment> AddCommentAsync(long issueId, long occurrenceId, [Body] CreateCommentRequest request, CancellationToken cancellationToken);

	/// <summary>Snoozes one occurrence using its instance ID, not the stable occurrence_id.</summary>
	[Post("/issues/{issueId}/occurrences/{id}/snooze/")]
	Task<MessageResponse> SnoozeOccurrenceAsync(long issueId, long id, [Body] SnoozeOccurrenceRequest request, CancellationToken cancellationToken);
}
