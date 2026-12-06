# Testing

## Offline tests

```shell
dotnet build Intruder.Api/Intruder.Api.csproj -c Release
dotnet test --project Intruder.Api.Test/Intruder.Api.Test.csproj -c Release
dotnet format Intruder.Api.slnx --verify-no-changes --no-restore
dotnet build Intruder.Api/Intruder.Api.csproj -c Release -p:CodacyParity=true
```

Unit tests use an in-memory HTTP handler; no Intruder account is needed. Published-contract fixtures come from the assembled specification and exercise each supported Refit operation. Tests cover bearer headers, paths, JSON bodies and response deserialization, CSV filters, pagination, cancellation, retry limits, Retry-After seconds/dates and shared pacing. Fixtures use documentation data and reserved example addresses.

`EveryRefitMethodHasAContractTest` fails, naming the method, when a Refit interface method has no entry in `Fixtures/contracts.json`, or when two entries exercise the same method. Add a contract entry with every new endpoint.

The Codacy coverage percentage counts coverable lines only. Models (auto-properties are compiler generated and excluded by `coverage.config`) and Refit interfaces have none, so Codacy lists them as uncovered files without lowering the percentage. Read the `coverage` artifact's cobertura report for uncovered lines.

## Live integration tests

Live API validation is deferred for the initial implementation pending paid-plan API access. Offline tests validate the published contracts.

An Intruder account admin creates a personal token under Profile > API access tokens. The token grants full account access. These tests make read-only requests; they do not start scans, modify targets, snooze issues or post comments.

Set user secret `Intruder:Token` for `Intruder.Api.IntegrationTest/Intruder.Api.IntegrationTest.csproj` (user-secrets ID `intruder-api-integration-tests`) using a local terminal or secrets manager. Alternatively, set environment variable `Intruder__Token` in the invoking process. Keep its value out of command history, logs and source control.

```shell
dotnet test --project Intruder.Api.IntegrationTest/Intruder.Api.IntegrationTest.csproj
```

PanoramicData staff can resolve the shared Passbolt resource named `intruder` without printing its password:

```powershell
./Run-IntegrationTests.ps1 -UsePassbolt
```

The wrapper uses the private sibling skill, passes the token to the test process through its environment and restores the prior value afterward. Credentials must be configured for that skill. It is a local development tool, not a package dependency.

Missing credentials cause an explicit test failure naming `Intruder:Token`, `Intruder__Token` and the Passbolt resource. Tests are not skipped. Test collections run serially; a shared client enforces at least 1,050 ms between request starts, including retries, for trial-account limits. Other running processes still share the account's quota.

The live suite verifies health, enumerates targets, lists scans and issues, retrieves a scan/occurrences when available, and reads licenses and fixed occurrences. Empty inventories are valid; detailed scan/occurrence assertions need existing data. Entitlement-dependent AI pentests and mutating operations are verified offline. CI runs unit tests and compiles the integration project; live tests are an explicit local action requiring credentials.
