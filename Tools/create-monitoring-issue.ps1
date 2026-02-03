# 建立 StatCardList 監控計畫 GitHub Issue
# 使用 GitHub CLI (gh) 建立 issue

param(
    [Parameter(Mandatory=$true)]
    [string]$Repository,
    
    [Parameter(Mandatory=$true)]
    [string]$Title,
    
    [Parameter(Mandatory=$false)]
    [string]$Labels = "",
    
    [Parameter(Mandatory=$true)]
    [string]$Content,
    
    [Parameter(Mandatory=$false)]
    [string[]]$Assignees = @(),
    
    [Parameter(Mandatory=$false)]
    [string]$Milestone = "",
    
    [switch]$DryRun,
    
    [switch]$SkipBrowser
)

$ErrorActionPreference = "Stop"

# 檢查 gh CLI 是否已安裝
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
    Write-Error "GitHub CLI (gh) 未安裝。請執行: winget install GitHub.cli"
    exit 1
}

# 檢查是否已登入
$authStatus = gh auth status 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Error "請先登入 GitHub CLI: gh auth login"
    exit 1
}

# 準備 issue 內容
Write-Host "使用提供的內容..." -ForegroundColor Cyan
$issueContent = $Content

if ($DryRun) {
    Write-Host "`n===== DRY RUN MODE =====" -ForegroundColor Yellow
    Write-Host "Repository: $Repository" -ForegroundColor Cyan
    Write-Host "Title: $Title" -ForegroundColor Cyan
    Write-Host "Labels: $Labels" -ForegroundColor Cyan
    if ($Assignees.Count -gt 0) {
        Write-Host "Assignees: $($Assignees -join ', ')" -ForegroundColor Cyan
    }
    if (-not [string]::IsNullOrEmpty($Milestone)) {
        Write-Host "Milestone: $Milestone" -ForegroundColor Cyan
    }
    Write-Host "`nIssue Content Preview (前 500 字元):" -ForegroundColor Cyan
    Write-Host $issueContent.Substring(0, [Math]::Min(500, $issueContent.Length))
    Write-Host "`n... (內容已截斷，完整內容共 $($issueContent.Length) 字元)" -ForegroundColor Gray
    Write-Host "`n移除 -DryRun 參數以實際建立 issue" -ForegroundColor Yellow
    exit 0
}

Write-Host "`n建立 GitHub Issue..." -ForegroundColor Cyan
Write-Host "Repository: $Repository" -ForegroundColor Gray
Write-Host "Title: $Title" -ForegroundColor Gray
if (-not [string]::IsNullOrEmpty($Labels)) {
    Write-Host "Labels: $Labels" -ForegroundColor Gray
}

try {
    # 建立暫存檔案（避免指令列長度限制）
    $tempFile = [System.IO.Path]::GetTempFileName()
    $issueContent | Out-File -FilePath $tempFile -Encoding UTF8 -NoNewline
    
    # 建立 gh CLI 指令參數
    $ghArgs = @(
        "issue", "create",
        "--repo", $Repository,
        "--title", $Title,
        "--body-file", $tempFile
    )
    
    # 加入可選參數
    if (-not [string]::IsNullOrEmpty($Labels)) {
        $ghArgs += "--label"
        $ghArgs += $Labels
    }
    
    if ($Assignees.Count -gt 0) {
        $ghArgs += "--assignee"
        $ghArgs += ($Assignees -join ',')
    }
    
    if (-not [string]::IsNullOrEmpty($Milestone)) {
        $ghArgs += "--milestone"
        $ghArgs += $Milestone
    }
    
    # 使用 gh CLI 建立 issue
    $issueUrl = & gh @ghArgs
    
    # 清理暫存檔
    Remove-Item $tempFile -Force
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "`n✅ Issue 建立成功！" -ForegroundColor Green
        Write-Host "URL: $issueUrl" -ForegroundColor Cyan
        Write-Host "`n請分享此 URL 給團隊成員進行審查。" -ForegroundColor Yellow
        
        # 嘗試在瀏覽器開啟（Windows only）
        if (-not $SkipBrowser -and $env:OS -match "Windows") {
            $openBrowser = Read-Host "`n是否在瀏覽器開啟？(Y/n)"
            if ($openBrowser -ne 'n' -and $openBrowser -ne 'N') {
                Start-Process $issueUrl
            }
        }
        
        # 輸出 issue URL（供自動化使用）
        return $issueUrl
    } else {
        Write-Error "建立 issue 失敗（錯誤碼: $LASTEXITCODE）"
        exit 1
    }
} catch {
    Write-Error "發生錯誤: $_"
    exit 1
}
