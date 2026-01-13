[CmdletBinding()]
param(
    [ValidateSet('Debug','Release')]
    [string]$Configuration = 'Debug',

    [ValidateSet('AnyCPU','x86','x64')]
    [string]$Platform = 'AnyCPU',

    # Allow running any test project in this repo (relative to repo root or absolute path)
    [string]$TestProjectPath = 'ImportExcel.UnitTests\ImportExcel.UnitTests.csproj',

    # Optional override if the built test assembly name/path doesn't match the project name
    [string]$TestDllPath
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

function Get-AssemblyNameFromCsproj([string]$CsprojPath) {
    try {
        [xml]$xml = Get-Content -LiteralPath $CsprojPath

        # Most legacy csproj files use the MSBuild 2003 XML namespace.
        $ns = New-Object System.Xml.XmlNamespaceManager($xml.NameTable)
        $ns.AddNamespace('msb', 'http://schemas.microsoft.com/developer/msbuild/2003')

        $node = $xml.SelectSingleNode('//msb:Project/msb:PropertyGroup/msb:AssemblyName', $ns)
        if ($node -and -not [string]::IsNullOrWhiteSpace($node.InnerText)) {
            return $node.InnerText.Trim()
        }

        # Fallback for csproj without namespace.
        $node2 = $xml.SelectSingleNode('//Project/PropertyGroup/AssemblyName')
        if ($node2 -and -not [string]::IsNullOrWhiteSpace($node2.InnerText)) {
            return $node2.InnerText.Trim()
        }
    }
    catch {
        # ignore parse failures
    }

    return $null
}

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path

Write-Section "Repo root: $repoRoot"

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path $vswhere)) {
    throw "vswhere.exe not found at '$vswhere'. Please install Visual Studio / Build Tools 2017+." 
}

Write-Section 'Locating MSBuild + VSTest'
$installationPath = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild Microsoft.VisualStudio.Component.VSTest -property installationPath
if ([string]::IsNullOrWhiteSpace($installationPath)) {
    $installationPath = & $vswhere -latest -products * -requires Microsoft.Component.MSBuild -property installationPath
}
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

$vstestCandidates = @(
    (Join-Path $installationPath 'Common7\IDE\Extensions\TestPlatform\vstest.console.exe'),
    (Join-Path $installationPath 'Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe')
)
$vstest = $vstestCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $vstest) {
    throw "vstest.console.exe not found under '$installationPath'. Install the VS Test Platform component." 
}

Write-Host "MSBuild: $msbuild"
Write-Host "VSTest:  $vstest"

$solutionPath = Join-Path $repoRoot 'IP_Web.sln'
$testProjectPath = if ([System.IO.Path]::IsPathRooted($TestProjectPath)) { $TestProjectPath } else { (Join-Path $repoRoot $TestProjectPath) }
$nugetExe = Join-Path $repoRoot '.nuget\NuGet.exe'

if (-not (Test-Path $solutionPath)) { throw "Solution not found: $solutionPath" }
if (-not (Test-Path $testProjectPath)) { throw "Test project not found: $testProjectPath" }
if (-not (Test-Path $nugetExe)) { throw "NuGet.exe not found: $nugetExe" }

$testProjectPath = (Resolve-Path -LiteralPath $testProjectPath).Path
$testProjectDir = Split-Path -Parent $testProjectPath
$testProjectName = [System.IO.Path]::GetFileNameWithoutExtension($testProjectPath)
$testAssemblyName = Get-AssemblyNameFromCsproj $testProjectPath
if ([string]::IsNullOrWhiteSpace($testAssemblyName)) {
    $testAssemblyName = $testProjectName
}

Write-Section 'Restore (packages.config + PackageReference)'
Invoke-ExternalCommand $nugetExe @('restore', $solutionPath, '-NonInteractive', '-SolutionDirectory', $repoRoot)
Invoke-ExternalCommand $nugetExe @('restore', $testProjectPath, '-NonInteractive', '-SolutionDirectory', $repoRoot)

# nuget.exe restore does not reliably restore PackageReference for legacy csproj.
Write-Section "MSBuild Restore $testProjectName ($Configuration|$Platform)"
Invoke-ExternalCommand $msbuild @(
    $testProjectPath,
    '/t:Restore',
    '/m',
    '/v:m',
    "/p:Configuration=$Configuration",
    "/p:Platform=$Platform"
)

Write-Section "Build $testProjectName ($Configuration|$Platform)"
Invoke-ExternalCommand $msbuild @(
    $testProjectPath,
    '/t:Build',
    '/m',
    '/v:m',
    "/p:Configuration=$Configuration",
    "/p:Platform=$Platform"
)

$testDll = $null
if (-not [string]::IsNullOrWhiteSpace($TestDllPath)) {
    $testDll = if ([System.IO.Path]::IsPathRooted($TestDllPath)) { $TestDllPath } else { (Join-Path $repoRoot $TestDllPath) }
    if (-not (Test-Path $testDll)) {
        throw "Test DLL not found (from -TestDllPath): $testDll"
    }
}
else {
    $testDll = Join-Path $testProjectDir "bin\$Configuration\$testAssemblyName.dll"
    if (-not (Test-Path $testDll)) {
        throw "Test DLL not found after build: $testDll"
    }
}

$resultsDir = Join-Path $repoRoot "TestResults\$testProjectName"
New-Item -ItemType Directory -Force -Path $resultsDir | Out-Null

$trxName = "${testProjectName}_${Configuration}_${Platform}.trx"

Write-Section 'Run tests'
Invoke-ExternalCommand $vstest @(
    $testDll,
    "/ResultsDirectory:$resultsDir",
    "/Logger:trx;LogFileName=$trxName"
)

$trxPath = Join-Path $resultsDir $trxName
if (-not (Test-Path $trxPath)) {
    throw "TRX not found: $trxPath"
}

Write-Section 'Test summary (from TRX)'
[xml]$trx = Get-Content -LiteralPath $trxPath
$counters = $trx.TestRun.ResultSummary.Counters
if ($null -eq $counters) {
    Write-Host "TRX written: $trxPath"
    exit 0
}

$passed = [int]$counters.passed
$failed = [int]$counters.failed
$total = [int]$counters.total

# Some adapters (e.g., xUnit) may not populate notExecuted for skipped tests.
# Prefer counters.notExecuted when it is meaningful, otherwise infer from total/executed.
$executed = 0
if ($null -ne $counters.executed) {
    $executed = [int]$counters.executed
}

$notExecuted = 0
if ($null -ne $counters.notExecuted) {
    $notExecuted = [int]$counters.notExecuted
}

$skipped = if ($notExecuted -gt 0) { $notExecuted } else { [Math]::Max(0, $total - $executed) }

Write-Host "Total:   $total"
Write-Host "Passed:  $passed"
Write-Host "Failed:  $failed"
Write-Host "Skipped: $skipped"
Write-Host "TRX:     $trxPath"

$failureReportPath = Join-Path $resultsDir ($trxName -replace '\.trx$', '.failures.txt')

Write-Section 'Failure report'
if ($failed -le 0) {
    "No failed tests." | Set-Content -LiteralPath $failureReportPath -Encoding UTF8
    Write-Host "Failures: (none)"
    Write-Host "Report:   $failureReportPath"
}
else {
    $lines = New-Object System.Collections.Generic.List[string]
    $lines.Add("TRX: $trxPath")
    $lines.Add("Generated: $(Get-Date -Format o)")
    $lines.Add('')

    $results = @($trx.TestRun.Results.UnitTestResult)
    foreach ($result in $results) {
        $outcome = [string]$result.outcome
        if ($outcome -eq 'Passed') { continue }

        $testName = [string]$result.testName
        $computerName = [string]$result.computerName

        $message = $null
        $stack = $null

        if ($result.Output -and $result.Output.ErrorInfo) {
            $message = [string]$result.Output.ErrorInfo.Message
            $stack = [string]$result.Output.ErrorInfo.StackTrace
        }

        $lines.Add("Outcome: $outcome")
        if (-not [string]::IsNullOrWhiteSpace($testName)) { $lines.Add("Test:    $testName") }
        if (-not [string]::IsNullOrWhiteSpace($computerName)) { $lines.Add("Machine: $computerName") }

        if (-not [string]::IsNullOrWhiteSpace($message)) {
            $lines.Add('Message:')
            $lines.Add($message.Trim())
        }
        if (-not [string]::IsNullOrWhiteSpace($stack)) {
            $lines.Add('StackTrace:')
            $lines.Add($stack.Trim())
        }

        $lines.Add('')
        $lines.Add(('-' * 80))
        $lines.Add('')
    }

    $lines | Set-Content -LiteralPath $failureReportPath -Encoding UTF8
    Write-Host "Failures: $failed"
    Write-Host "Report:   $failureReportPath"
}

if ($failed -gt 0) { exit 1 }
exit 0
