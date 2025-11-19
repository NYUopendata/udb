# 批量生成學生類 Definition JSON 和修改類別
# 此腳本會：
# 1. 讀取每個 DefinitionCollection 類別
# 2. 實例化並匯出 JSON
# 3. 修改類別加入 JSON 載入邏輯

$ErrorActionPreference = "Continue"

# 編譯並載入專案
$solutionPath = "C:\code\udb\IP_Web.code-workspace"
$projectPath = "C:\code\udb\IP_Web.Domain.Student\IP_Web.Domain.Student.csproj"
$outputJsonPath = "C:\code\udb\slnOpenInfo\Static\udata\json\113\學生類"

# 確保輸出目錄存在
if (-not (Test-Path $outputJsonPath)) {
    New-Item -ItemType Directory -Path $outputJsonPath -Force | Out-Null
}

Write-Host "正在編譯專案..." -ForegroundColor Cyan
dotnet build $projectPath --configuration Debug --no-incremental 2>&1 | Out-Null

if ($LASTEXITCODE -ne 0) {
    Write-Host "編譯失敗，但繼續處理..." -ForegroundColor Yellow
}

# 定義要處理的類別清單
$definitionClasses = @(
    "StatGraduateStudent",
    "StatForeignStudent", 
    "StatUniversityGraduateStudent",
    "SirdFreshmanSource",
    "StatForeignGraduateStudent",
    "StatUniversityStudent",
    "StatStudentChina",
    "StatStudentOverseasHK",
    "StatOutlandStudent",
    "SirdJointDualDegreeCase108",
    "SirdJointDualDegreeStudent",
    "SirdJointDualTransnationalDegree108",
    "SirdContinuingEducationAndExchangeStudent108",
    "StatDropOutStudent",
    "StatSuspendStudent",
    "StatUniversityDropOutStudent",
    "StatUniversitySuspendStudent",
    "SirdParticipation",
    "SirdUniversityParticipation"
)

Write-Host "`n將處理 $($definitionClasses.Count) 個定義類別..." -ForegroundColor Green

foreach ($className in $definitionClasses) {
    $fullClassName = "${className}DefinitionCollection"
    $jsonFileName = "${className}.json"
    $jsonFilePath = Join-Path $outputJsonPath $jsonFileName
    
    Write-Host "`n處理: $fullClassName" -ForegroundColor Yellow
    Write-Host "  -> JSON: $jsonFileName"
    
    # 這裡需要使用反射載入類別並匯出 JSON
    # 由於編譯可能有問題，我們直接從源碼解析並生成 JSON
    Write-Host "  (需要手動實現匯出邏輯)" -ForegroundColor Gray
}

Write-Host "`n完成！" -ForegroundColor Green
Write-Host "接下來需要：" -ForegroundColor Cyan
Write-Host "1. 為每個類別生成 JSON 檔案"
Write-Host "2. 修改類別加入 JSON 載入邏輯"
