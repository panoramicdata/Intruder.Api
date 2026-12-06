[CmdletBinding()]
param(
	[switch]$UsePassbolt
)

$ErrorActionPreference = 'Stop'
$previousToken = $env:Intruder__Token
try {
	if ($UsePassbolt) {
		$passboltPath = Join-Path -Path (Split-Path -Path $PSScriptRoot -Parent) -ChildPath 'PanoramicData.Skills/.github/skills/passbolt/Passbolt.ps1'
		if (-not (Test-Path -LiteralPath $passboltPath)) {
			throw "Passbolt skill not found at $passboltPath. Set user secret Intruder:Token or environment variable Intruder__Token instead."
		}

		$resourceJson = & $passboltPath -Action get-resource-by-name -Name intruder -Json -RevealSecret
		if ($LASTEXITCODE -ne 0) {
			throw 'Could not read Passbolt resource intruder. Set user secret Intruder:Token or environment variable Intruder__Token instead.'
		}

		$resource = $resourceJson | ConvertFrom-Json
		$env:Intruder__Token = $resource.Password
		if ([string]::IsNullOrWhiteSpace($env:Intruder__Token)) {
			throw 'Passbolt resource intruder has no password. Set its password to the personal Intruder token, or set user secret Intruder:Token.'
		}
	}

	dotnet test --project (Join-Path -Path $PSScriptRoot -ChildPath 'Intruder.Api.IntegrationTest/Intruder.Api.IntegrationTest.csproj')
	$testExitCode = $LASTEXITCODE
}
finally {
	$env:Intruder__Token = $previousToken
}

exit $testExitCode
