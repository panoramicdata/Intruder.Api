# Publishing

The `publish` job runs in the GitHub `nuget` environment, so each release waits for David's approval and matches the Trusted Publishing policy's environment.

## Before the first release

1. Merge the reviewed implementation after CI and Codacy pass.
2. Register a NuGet Trusted Publishing policy for user `david_n_m_bond`, repository owner `panoramicdata`, repository `Intruder.Api`, workflow `ci.yml`, environment `nuget`.
3. Verify the GitHub `nuget` environment requires approval from `davidnmbond`. It was configured during repository setup.
4. Obtain David's approval to publish, then run the root `Publish.ps1` from an up-to-date, clean main checkout. It creates a bare semantic-version tag and verifies the release workflow result.

The workflow exchanges a GitHub OIDC identity using `NuGet/login@v1` for a short-lived NuGet key, then pushes the built package and symbols. It stores no long-lived NuGet API key. The exact command follows [Microsoft's Trusted Publishing guidance](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing). The publish job downloads CI's artifacts rather than rebuilding them; symbol packages are generated alongside the package and pushed with it.

## Governance assessment limitations

Run the private sibling nuget skill against this checkout:

```powershell
../PanoramicData.Skills/.github/skills/nuget/NuGet.ps1 -Action assess -PackageName Intruder.Api -RepoPath (Get-Location).Path
```

The current skill has two stale checks, which are recorded rather than hidden:

- Its Trusted Publishing detector rejects any `--api-key` argument or `NUGET_API_KEY` text. NuGet's official `NuGet/login` action returns a short-lived key with that output name; the reference Tenable.Api workflow uses that documented exchange. No repository secret named NUGET_API_KEY is used here.
- It compares Publish.ps1 to an older template byte-for-byte. This checkout retains the newer Tenable.Api reference script with publish verification, retrying tag pushes and project-scoped version discovery. Replacing it with the older template would remove those checks and introduce Write-Host findings.

The project explicitly declares nullable, implicit usings, copyright, MIT licensing and packaged README metadata so the skill can detect them. Central package management, version.json, LICENSE and bare-tag-only publishing are included. Absence of a published Intruder.Api version is expected until approval and the first release.
