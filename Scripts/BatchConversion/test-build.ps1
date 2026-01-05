Write-Host "=== 編譯測試 StatStudentDefinitionCollection ===" -ForegroundColor Cyan
Write-Host ""

# 設定路徑
$solutionPath = "C:\code\udb\IP_Web.sln"
$projectPath = "C:\code\udb\IP_Web.Domain.Student\IP_Web.Domain.Student.csproj"

# 檢查檔案是否存在
if (Test-Path $projectPath) {
    Write-Host "✓ 找到專案檔案: $projectPath" -ForegroundColor Green
} else {
    Write-Host "✗ 找不到專案檔案: $projectPath" -ForegroundColor Red
    exit 1
}

# 檢查 JSON 檔案
$jsonPath = "C:\code\udb\slnOpenInfo\Static\udata\json\StatStudent.json"
if (Test-Path $jsonPath) {
    Write-Host "✓ 找到 JSON 檔案: $jsonPath" -ForegroundColor Green
} else {
    Write-Host "✗ 找不到 JSON 檔案: $jsonPath" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "開始編譯專案..." -ForegroundColor Yellow

# 嘗試編譯專案
try {
    $result = dotnet build $projectPath 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ 編譯成功！" -ForegroundColor Green
        Write-Host ""
        Write-Host "=== 編譯完成 ===" -ForegroundColor Cyan
    } else {
        Write-Host "✗ 編譯失敗" -ForegroundColor Red
        Write-Host ""
        Write-Host "錯誤訊息:" -ForegroundColor Yellow
        Write-Host $result
    }
} catch {
    Write-Host "✗ 發生錯誤: $_" -ForegroundColor Red
}

Write-Host ""
Write-Host "按任意鍵繼續..."
Read-Host "請按 Enter 繼續"
