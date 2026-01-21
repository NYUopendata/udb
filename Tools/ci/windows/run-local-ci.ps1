[CmdletBinding()]
param(
    [ValidateSet('Debug','Release')]
    [string]$Configuration = 'Debug',

    [string]$ImageTag = 'ipweb/windows-ci:net48',

    [switch]$SkipBuild
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Write-Section([string]$Title) {
    Write-Host ''
    Write-Host ('=' * 80)
    Write-Host $Title
    Write-Host ('=' * 80)
}

function Invoke-ExternalCommand {
    param(
        [Parameter(Mandatory = $true)][string]$FilePath,
        [Parameter(Mandatory = $false)][string[]]$Arguments = @()
    )

    & $FilePath @Arguments
    if ($LASTEXITCODE -ne 0) {
        $argText = if ($Arguments -and $Arguments.Count -gt 0) { ($Arguments -join ' ') } else { '' }
        throw ("Command failed with exit code {0}: {1} {2}" -f $LASTEXITCODE, $FilePath, $argText)
    }
}

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$dockerfile = Join-Path $PSScriptRoot 'Dockerfile'

Write-Section "Repo root: $repoRoot"

if (-not (Test-Path $dockerfile)) {
    throw "Dockerfile not found: $dockerfile"
}

if (-not $SkipBuild) {
    Write-Section "Build image: $ImageTag"
    Invoke-ExternalCommand 'docker' @(
        'build',
        '-t', $ImageTag,
        '-f', $dockerfile,
        $PSScriptRoot
    )
}

Write-Section 'Run container CI'
$mount = "$repoRoot:C:\\repo"
Invoke-ExternalCommand 'docker' @(
    'run',
    '--rm',
    '-v', $mount,
    '-w', 'C:\\repo',
    $ImageTag,
    'powershell',
    '-NoProfile',
    '-ExecutionPolicy', 'Bypass',
    '-File', 'C:\\repo\\Tools\\ci\\windows\\container-ci.ps1',
    '-Configuration', $Configuration
)
