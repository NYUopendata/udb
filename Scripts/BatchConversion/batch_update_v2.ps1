# PowerShell 腳本：批次更新剩餘的 DefinitionCollection 類別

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

$basePath = "IP_Web.Domain.Student\ServiceLayer\StatDefinition"
$successCount = 0
$skipCount = 0
$failCount = 0

Write-Host "開始批次更新 DefinitionCollection 類別..." -ForegroundColor Cyan
Write-Host ""

foreach ($file in $files) {
    $filePath = Join-Path $basePath $file
    
    if (-not (Test-Path $filePath)) {
        Write-Host "  [跳過] $file (檔案不存在)" -ForegroundColor Yellow
        $skipCount++
        continue
    }
    
    $content = Get-Content $filePath -Raw -Encoding UTF8
    
    # 檢查是否已經轉換過
    if ($content -match "LoadFromJson") {
        Write-Host "  [跳過] $file (已轉換)" -ForegroundColor Yellow
        $skipCount++
        continue
    }
    
    $className = $file -replace "\.cs$", ""
    $jsonFileName = $className -replace "DefinitionCollection$", ".json"
    
    # 1. 添加 using 語句
    if ($content -notmatch "using System\.Configuration;") {
        $usingBlock = "using System;`r`nusing System.Configuration;`r`nusing System.IO;"
        $content = $content -replace "using System;", $usingBlock
    }
    
    # 2. 找出建構函式的開頭
    $constructorPattern = "public\s+$className\s*\(\)\s*\{"
    
    if ($content -match $constructorPattern) {
        # 找到建構函式的完整內容（包括結束的 }）
        $startIndex = $content.IndexOf($Matches[0])
        $braceCount = 0
        $inConstructor = $false
        $endIndex = -1
        
        for ($i = $startIndex; $i -lt $content.Length; $i++) {
            $char = $content[$i]
            if ($char -eq '{') {
                $braceCount++
                $inConstructor = $true
            }
            elseif ($char -eq '}') {
                $braceCount--
                if ($inConstructor -and $braceCount -eq 0) {
                    $endIndex = $i
                    break
                }
            }
        }
        
        if ($endIndex -gt $startIndex) {
            $originalConstructor = $content.Substring($startIndex, $endIndex - $startIndex + 1)
            $originalBody = $content.Substring($startIndex + $Matches[0].Length, $endIndex - $startIndex - $Matches[0].Length)
            
            # 創建新的建構函式
            $newConstructor = @"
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
                Console.WriteLine("Loading JSON definition failed: {ex.Message}, using default definitions.");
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
        {$originalBody
        }
"@
            
            # 替換建構函式
            $content = $content.Remove($startIndex, $endIndex - $startIndex + 1).Insert($startIndex, $newConstructor)
            
            # 儲存修改後的檔案
            [System.IO.File]::WriteAllText($filePath, $content, [System.Text.Encoding]::UTF8)
            
            Write-Host "  [成功] $file" -ForegroundColor Green
            $successCount++
        }
        else {
            Write-Host "  [失敗] $file (無法解析建構函式)" -ForegroundColor Red
            $failCount++
        }
    }
    else {
        Write-Host "  [失敗] $file (找不到建構函式)" -ForegroundColor Red
        $failCount++
    }
}

Write-Host ""
Write-Host "Batch update completed!" -ForegroundColor Cyan
Write-Host "  Success: $successCount" -ForegroundColor Green
Write-Host "  Skipped: $skipCount" -ForegroundColor Yellow
Write-Host "  Failed: $failCount" -ForegroundColor Red

