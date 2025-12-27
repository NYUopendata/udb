# 批次更新剩餘的 DefinitionCollection 類別以支援 JSON 載入
# 執行方式: .\batch_update_remaining_definitions.ps1

$ErrorActionPreference = "Stop"

# 定義需要處理的檔案列表
$files = @(
    "SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection.cs",
    "SirdUniversityParticipationDefinitionCollection.cs",
    "SirdUniversityPartTimeStipendSituationDefinitionCollection.cs",
    "SirdUniversityStudentOutsideSchoolTrainingDefinitionCollection.cs",
    "StatDepartmentRegistrationRateDefinitionCollection.cs",
    "StatDropOutStudent_NewDefinitionCollection.cs",
    "StatSuspendStudent_NewDefinitionCollection.cs",
    "StatSystemRegistrationRateDefinitionCollection.cs",
    "StatUniversityDropOutStudentDefinitionCollection.cs",
    "StatUniversityDropOutStudent_NewDefinitionCollection.cs",
    "StatUniversityRegistrationRateDefinitionCollection.cs",
    "StatUniversitySuspendStudentDefinitionCollection.cs",
    "StatUniversitySuspendStudent_NewDefinitionCollection.cs",
    "StudbChineseDegreeDropOutStatusDefinitionCollection.cs",
    "StudbChineseDegreeSuspensionStatusDefinitionCollection.cs",
    "StudbUniversityStudentSchoolAttendanceRateDefinitionCollection.cs"
)

$basePath = "c:\code\udb\IP_Web.Domain.Student\ServiceLayer\StatDefinition"

Write-Host "開始批次更新 $($files.Count) 個 DefinitionCollection 檔案..." -ForegroundColor Cyan
Write-Host ""

$successCount = 0
$failCount = 0
$skippedCount = 0

foreach ($file in $files) {
    $filePath = Join-Path $basePath $file
    
    if (-not (Test-Path $filePath)) {
        Write-Host "  [跳過] $file - 檔案不存在" -ForegroundColor Yellow
        $skippedCount++
        continue
    }
    
    try {
        $content = Get-Content $filePath -Raw -Encoding UTF8
        
        # 檢查是否已經包含 LoadFromJson（避免重複處理）
        if ($content -match "LoadFromJson") {
            Write-Host "  [跳過] $file - 已經包含 JSON 載入功能" -ForegroundColor Yellow
            $skippedCount++
            continue
        }
        
        # 取得類別名稱（去掉 .cs）
        $className = $file -replace "\.cs$", ""
        $jsonFileName = $className -replace "DefinitionCollection$", ".json"
        
        # 1. 添加 using 語句（如果還沒有）
        if ($content -notmatch "using System\.Configuration;") {
            $content = $content -replace "(using System;)", "`$1`r`nusing System.Configuration;`r`nusing System.IO;"
        }
        
        # 2. 找出建構函式並替換
        # 匹配模式：public ClassName() { List<IStatDefinition> ...
        $escapedClassName = [regex]::Escape($className)
        $pattern = "public $escapedClassName\(\)\s*\{\s*(List<IStatDefinition>)"
        
        if ($content -match $pattern) {
            $replacement = @"
public $className()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath();
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(`"`$``载入 JSON 定义失败: {ex.Message}，使用预设定义。`");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "$jsonFileName"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "$jsonFileName"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "$jsonFileName")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            List<IStatDefinition>
"@
            
            $content = $content -replace $pattern, $replacement
            
            # 儲存修改後的檔案
            Set-Content -Path $filePath -Value $content -Encoding UTF8 -NoNewline
            
            Write-Host "  [成功] $file" -ForegroundColor Green
            $successCount++
        }
        else {
            Write-Host "  [失敗] $file - 找不到建構函式模式" -ForegroundColor Red
            $failCount++
        }
    }
    catch {
        Write-Host "  [錯誤] $file - $($_.Exception.Message)" -ForegroundColor Red
        $failCount++
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "處理完成！" -ForegroundColor Green
Write-Host "  成功: $successCount 個檔案" -ForegroundColor Green
Write-Host "  跳過: $skippedCount 個檔案" -ForegroundColor Yellow
Write-Host "  失敗: $failCount 個檔案" -ForegroundColor Red
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "提示：" -ForegroundColor Cyan
Write-Host "1. 請檢查修改後的檔案是否正確" -ForegroundColor White
Write-Host "2. 需要為這些類別建立對應的 JSON 檔案" -ForegroundColor White
Write-Host "3. JSON 檔案應放在: slnOpenInfo\Static\udata\json\113\學生類\" -ForegroundColor White
