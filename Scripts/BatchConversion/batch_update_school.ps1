# 校務類 DefinitionCollection 批次轉換腳本
# 依據 DefinitionCollection_JSON轉換指南.md 執行

$ErrorActionPreference = "Stop"
$schoolPath = "c:\code\udb\IP_Web.Domain.School\ServiceLayer\StatDefinition"
$files = Get-ChildItem $schoolPath -Filter "*DefinitionCollection.cs"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "校務類 DefinitionCollection 批次轉換" -ForegroundColor Yellow
Write-Host "========================================`n" -ForegroundColor Cyan
Write-Host "找到 $($files.Count) 個檔案待轉換`n" -ForegroundColor Green

$successCount = 0
$errorCount = 0
$errors = @()

foreach ($file in $files) {
    try {
        Write-Host "處理: $($file.Name)..." -ForegroundColor White -NoNewline
        
        $content = Get-Content $file.FullName -Raw -Encoding UTF8
        $className = $file.BaseName
        $jsonFileName = $className -replace 'DefinitionCollection$', ''
        
        # 檢查是否已轉換
        if ($content -match 'LoadFromJson') {
            Write-Host " [已轉換]" -ForegroundColor Yellow
            continue
        }
        
        # 構建新的建構函式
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
                Console.WriteLine(`$"Loading JSON definition failed: {ex.Message}, using default definitions.");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "$jsonFileName.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "$jsonFileName.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "$jsonFileName.json")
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
"@
        
        # 替換建構函式
        $pattern = 'public\s+' + $className + '\s*\(\)\s*\{[^}]*List<IStatDefinition>\s+currentDefinitionList\s*='
        $replacement = "$newConstructor currentDefinitionList ="
        
        $newContent = $content -replace $pattern, $replacement
        
        # 添加 using 語句（如果不存在）
        if ($newContent -notmatch 'using System\.Configuration') {
            $newContent = $newContent -replace '(using System;)', "`$1`nusing System.Configuration;`nusing System.IO;"
        }
        
        # 修改結尾 - 在 AddVersion 後添加結尾大括號
        $newContent = $newContent -replace '(AddVersion\("Current", currentDefinitionList\);\s+)\}(\s+)\}(\s+)\}', "`$1`n        }`n    }`n}"
        
        # 寫回檔案
        $utf8 = New-Object System.Text.UTF8Encoding(`$false)
        [System.IO.File]::WriteAllText($file.FullName, $newContent, $utf8)
        
        Write-Host " ✅" -ForegroundColor Green
        $successCount++
    }
    catch {
        Write-Host " ❌ Error: $($_.Exception.Message)" -ForegroundColor Red
        $errorCount++
        $errors += @{
            File = $file.Name
            Error = $_.Exception.Message
        }
    }
}

Write-Host ""

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "轉換完成" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "成功: $successCount" -ForegroundColor Green
Write-Host "失敗: $errorCount" -ForegroundColor Red

if ($errors.Count -gt 0) {
    Write-Host "`n錯誤詳情:" -ForegroundColor Red
    foreach ($err in $errors) {
        Write-Host "  - $($err.File): $($err.Error)" -ForegroundColor Yellow
    }
}
