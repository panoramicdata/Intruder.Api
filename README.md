# Intruder.Api

[![CI](https://github.com/panoramicdata/Intruder.Api/actions/workflows/ci.yml/badge.svg)](https://github.com/panoramicdata/Intruder.Api/actions/workflows/ci.yml)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/f9f5ca725aaa4fe1a1e0b60a8a89ccbb)](https://app.codacy.com/gh/panoramicdata/Intruder.Api/dashboard?utm_source=gh&utm_medium=referral&utm_content=&utm_campaign=Badge_grade)

A hand-written Refit 17.1.0 client for [Intruder REST API v1](https://developers.intruder.io), targeting .NET 11.

## Authentication

API access requires an eligible paid plan. An account administrator creates a personal token under **Profile > API access tokens**. Tokens provide full account access with no scopes. Store the token outside source control. Requests use `Authorization: Bearer <token>` at `https://api.intruder.io/v1/`.

## Inventory and ISMS evidence

```csharp
using Intruder.Api;
using Intruder.Api.Options;

using var client = new IntruderClient(token);
var filters = new TargetListOptions { TagNames = ["production"] };
await foreach (var target in Pagination.ReadAllAsync(
	(limit, offset, ct) => client.Targets.ListAsync(
		filters with { Limit = limit, Offset = offset }, ct), cancellationToken))
{
	Console.WriteLine($"{target.Id}: {target.Address}, {target.IpAddress}, {target.LastScanned:O}, {target.TargetStatus}");
}

var scans = await client.Scans.ListAsync(new ScanListOptions(), cancellationToken);
var scan = await client.Scans.GetAsync(scans.Results[0].Id, cancellationToken);
Console.WriteLine($"{scan.Name}: {scan.Status}, {scan.StartTime:O} to {scan.CompletedTime:O}");

var issues = await client.Issues.ListAsync(new IssueListOptions
{
	Severity = "high",
	Snoozed = false,
	TargetAddresses = ["192.0.2.10"]
}, cancellationToken);
```

Use `Pagination.ReadAllAsync` for each list to collect a complete inventory. It accepts a delegate for any paginated endpoint, preserves captured filters, starts at offset zero, and requests up to 100 records. It uses the presence of `next` to continue without requesting server-supplied URLs. Cancellation, HTTP errors and malformed non-advancing pages fail the enumeration. This is a live inventory, not a transactional snapshot; record collection time and reconcile counts if the account changes during collection.

Reconcile target `Address`, `DisplayAddress`, `IpAddress` and `Hostnames` against the IP Addresses Asset Register. Target `LastScanned` can be null. Scan listings contain creation dates and status; retrieve each scan for actual start/completion dates. A cancelled or unscanned target is not evidence of a completed security scan.

Issues expose severity and exploit likelihood, but the API has no issue-level status field. Derive open/snoozed state from each issue's occurrences (`Snoozed`, reason and expiry), and fixed evidence from `ListFixedOccurrencesAsync` (`RemediatedAt`). Use stable `OccurrenceId` to correlate findings across scans and Jira tickets. The shorter `Id` is an instance ID and can change; the snooze URL requires that instance ID. Comments and snoozing belong to occurrences. This library provides the source data; it does not create Jira tickets or assert an ISMS control has passed.

## Coverage

- Health; targets (list, add, CIDR-capable bulk add, delete); licenses.
- Scans (list, retrieve, start, cancel); scan schedule list/create/update/delete.
- Issues and filters, occurrences, fixed occurrences, affected targets, scanner output, occurrence comments and snoozing.
- Tags (list, add/remove on targets), attack surface network services.
- AI pentests (list/retrieve), findings by run/status, runs, retests, release tests and cancellation.

Scan schedules return a **non-paginated count/results envelope**. Bulk target creation returns either created targets (201) or an acceptance detail (202); `AddBulkAsync` exposes both through `ApiResponse<BulkTargetResponse>`. Dispose the response and inspect `IsSuccessful` / `Error`. Other methods throw Refit `ApiException` for HTTP errors; do not log response content without checking it for sensitive account data.

The specification includes the complete reference index; target API-schema uploads and target authentication management are outside this initial client scope. Scan PDF reports are available through the portal; Intruder does not provide a report-download API.

## Rate limits

Intruder allows 5,000 requests/hour per user, 150/minute on some endpoints, and one request/second for trials. The client defaults to one-second pacing shared across its endpoint interfaces and retries. Reuse a client; separate clients and processes share the user's quota. Options can change pacing and set 0–10 retries (default 3).

Only explicit HTTP 429 responses are retried, with the request body replayed. Both `Retry-After` seconds and HTTP dates are honored, with exponential delay when absent. Retry delays also defer subsequent requests on this client. Other status codes and transport failures propagate without retries. Cancellation and the HTTP client's 100-second total timeout can interrupt a wait. Default transport disables redirects. A custom handler is owned by the client; configure it to avoid forwarding credentials across redirects.

## Build and tests

See [testing](docs/TESTING.md) for offline checks and trial-safe live tests. The specification assembly and model decisions are documented in [Specification](Specification/README.md).

## Release

[CHANGELOG](CHANGELOG.md) records changes. CI builds and tests the client and produces NuGet and symbol packages. Publication uses NuGet Trusted Publishing on a bare semantic-version tag through the protected `nuget` environment. The GitHub environment requires David's approval. Register the NuGet trusted publisher as described in [publishing](docs/PUBLISHING.md) before the first release. **Do not run Publish.ps1 or create a release tag until David approves publication.**

Licensed under MIT. Copyright © Panoramic Data Limited.
