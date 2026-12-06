# Intruder v1 specification

The upstream documentation has no single OpenAPI file. On 2026-12-05, the 42 reference Markdown pages linked by [llms.txt](https://developers.intruder.io/llms.txt) were fetched, their fenced JSON OpenAPI 3.1.1 fragments parsed, and their paths and component collections merged into `intruder-openapi.json`. The upstream server is `https://api.intruder.io` and paths include `/v1/`. The client uses the equivalent base URI ending in `/v1/` with Refit paths relative to that version prefix.

Duplicate component definitions were compared structurally; no conflicts were found. Local JSON references are validated by the contract suite. `x-sources` lists each exact upstream reference URL. `llms.txt` is the captured index. The complete specification is preserved, including target authentication and API schema endpoints outside this release's 34 supported operations.

## Models

DTOs were derived from component schemas and reviewed alongside the hand-written interfaces. Required properties are required C# members so missing evidence fields fail deserialization. Optional request properties are nullable and omitted when unset; explicitly false values remain present in PATCH bodies. Dates use DateOnly or DateTimeOffset as specified. Integers use long to avoid truncating IDs. Strings retain enum wire values, including future statuses. Extension data preserves future object fields. Response models do not invent issue status or report URLs.

The following upstream names have clearer client names:

| OpenAPI schema | Client model |
|---|---|
| ScanList | ScanSummary |
| Tags | Tag |
| Licenses | LicenseUsage |
| ScannerOutputList | ScannerOutput (wire scanner_output maps to Output) |
| AssessmentScheduleList | ScanSchedule |
| AssessmentScheduleListResponse | ScanScheduleResponse |
| AssessmentCreateRequest | StartScanRequest |
| AssessmentSchedulesCreateUpdateRequest | CreateScanScheduleRequest |
| PatchedAssessmentSchedulesCreateUpdateRequest | UpdateScanScheduleRequest |
| Paginated*List | PaginatedResponse&lt;T&gt; |

Inline response schemas use NoticeResponse and MessageResponse. BulkTargetRequest uses the non-deprecated addresses object and supports CIDR strings. BulkTargetResponse models both the 201 target array and 202 detail object; the Refit method retains status via ApiResponse.

## Refresh

Fetch the index and its reference Markdown pages again. Merge paths by path/method and components by component category/name, refusing inconsistent duplicates. Preserve the upstream definitions, validate every local reference, and review endpoint and schema changes before updating the hand-written interfaces. Update contract fixtures and run the offline suite, formatting checks and parity build. Document upstream changes in CHANGELOG.md.
