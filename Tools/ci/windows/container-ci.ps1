[CmdletBinding()]
param(
    [ValidateSet('Debug','Release')]
    [string]$Configuration = 'Debug'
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

Write-Section "Repo root: $repoRoot"

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path $vswhere)) {
    throw "vswhere.exe not found at '$vswhere'. Install Visual Studio Build Tools."
}

Write-Section 'Locating MSBuild'
$installationPath = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath
if ([string]::IsNullOrWhiteSpace($installationPath)) {
    throw 'No Visual Studio / Build Tools installation with MSBuild found.'
}

$msbuildCandidates = @(
    (Join-Path $installationPath 'MSBuild\Current\Bin\MSBuild.exe'),
    (Join-Path $installationPath 'MSBuild\15.0\Bin\MSBuild.exe')
)
$msbuild = $msbuildCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $msbuild) {
    throw "MSBuild.exe not found under '$installationPath'."
}

$nugetExe = Join-Path $repoRoot '.nuget\NuGet.exe'
if (-not (Test-Path $nugetExe)) {
    throw "NuGet.exe not found: $nugetExe"
}

$projectPath = Join-Path $repoRoot 'IP_Web.DataAccess.IP\IP_Web.DataAccess.IP.csproj'
if (-not (Test-Path $projectPath)) {
    throw "Project not found: $projectPath"
}

$importExcelProjectPath = Join-Path $repoRoot 'ImportExcel\ImportExcel.csproj'
if (-not (Test-Path $importExcelProjectPath)) {
    throw "Project not found: $importExcelProjectPath"
}

$solutionDir = $repoRoot + '\\'

Write-Section "Restore NuGet packages"
Invoke-ExternalCommand $nugetExe @(
    'restore',
    (Join-Path $repoRoot 'IP_Web.sln'),
    '-NonInteractive',
    '-SolutionDirectory', $repoRoot
)

Write-Section "Build IP_Web.DataAccess.IP ($Configuration)"
Invoke-ExternalCommand $msbuild @(
    $projectPath,
    '/t:Build',
    "/p:Configuration=$Configuration",
    "/p:SolutionDir=$solutionDir"
)

Write-Section "Build ImportExcel ($Configuration)"
Invoke-ExternalCommand $msbuild @(
    $importExcelProjectPath,
    '/t:Build',
    "/p:Configuration=$Configuration",
    "/p:SolutionDir=$solutionDir"
)

Write-Section "Run ImportExcel tests ($Configuration)"
$testScript = Join-Path $repoRoot 'Tools\Run-ImportExcel-UnitTests.ps1'
if (-not (Test-Path $testScript)) {
    throw "Test runner script not found: $testScript"
}

$testProjects = @(
    'ImportExcel.UnitTests\ImportExcel.UnitTests.csproj',
    'ImportExcel.functionalTests\ImportExcel.FunctionalTests.csproj',
    'ImportExcel.IntegrationTests\ImportExcel.IntegrationTests.csproj'
)

foreach ($testProject in $testProjects) {
    Write-Section "Run tests: $testProject ($Configuration)"
    Invoke-ExternalCommand 'powershell' @(
        '-NoProfile',
        '-ExecutionPolicy', 'Bypass',
        '-File', $testScript,
        '-Configuration', $Configuration,
        '-TestProjectPath', $testProject
    )
}
