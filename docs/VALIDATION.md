# Initial validation

Validation is against the published Intruder v1 documentation. David deferred live API validation because API-token access requires an eligible paid plan.

## Offline tests

- `dotnet test --project Intruder.Api.Test/Intruder.Api.Test.csproj -c Release --no-build --timeout 60s`: 58 passed, zero failed, zero skipped.
- All 34 supported operations are exercised through Refit and an in-memory HTTP handler.
- Tests include CSV/boolean/date filters, required evidence fields and forward-compatible statuses, body replay, Retry-After seconds/dates, retry exhaustion, cancellation, shared pacing and pagination.

## Build and analysis

- Client and unit-test Release build: zero warnings and zero errors.
- Client and unit-test `-p:CodacyParity=true` build: zero warnings and zero errors, with TreatWarningsAsErrors retained.
- Integration project Release build: zero warnings and zero errors; live execution deferred.
- Codacy PowerShell clean check: zero findings across Publish.ps1 and Run-IntegrationTests.ps1.
- Full dotnet format verification after a normal restore: passed.
- Whitespace and indentation follow .editorconfig; C#, XML, MSBuild and JSON use tabs.

## Specification

The 42 endpoint fragments merge without component conflicts. All 248 local JSON references resolve. The complete specification contains 68 schemas. The client exposes the requested 34 operations; authentication-management and API-schema-upload operations remain in the specification for future work.

## Governance and external setup

The nuget skill detects .NET 11, nullable/implicit usings, copyright, MIT licensing, packaged README, central package management, LICENSE and version.json. Its two remaining false positives concern the current Trusted Publishing token exchange and its older Publish.ps1 template; see [publishing](PUBLISHING.md).

Codacy repository analysis is enabled with the Panoramic Standard. The repository-specific CODACY_PROJECT_TOKEN secret is configured and expires on 2027-12-04. GitHub's nuget environment requires David's approval. NuGet.org Trusted Publishing registration remains a pre-release manual step. No release tag or package has been published.
