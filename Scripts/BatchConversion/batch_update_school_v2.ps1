# 校務類 DefinitionCollection 批次轉換腳本
$ErrorActionPreference = "Stop"
$schoolPath = "c:\code\udb\IP_Web.Domain.School\ServiceLayer\StatDefinition"
$files = Get-ChildItem $schoolPath -Filter "*DefinitionCollection.cs"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "校務類批次轉換 - 找到 $($files.Count) 個檔案" -ForegroundColor Yellow
Write-Host "========================================`n" -ForegroundColor Cyan

$successCount = 0
$errorCount = 0

foreach ($file in $files) {
    try {
        Write-Host "處理: $($file.Name)..." -NoNewline
        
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
        
        # 添加 using 語句
        if ($newContent -notmatch 'using System\.Configuration') {
            $newContent = $newContent -replace '(using System;)', "`$1`nusing System.Configuration;`nusing System.IO;"
        }
        
        # 修改結尾
        $closingBraces = @"
        }
    }
}
"@
        $newContent = $newContent -replace '(AddVersion\("Current", currentDefinitionList\);\s+)\}(\s+)\}(\s+)\}', "`$1$closingBraces"
        
        # 寫回檔案
        $utf8 = New-Object System.Text.UTF8Encoding(`$false)
        [System.IO.File]::WriteAllText($file.FullName, $newContent, $utf8)
        
        Write-Host " ✅" -ForegroundColor Green
        $successCount++
    }
    catch {
        Write-Host " ❌" -ForegroundColor Red
        $errorCount++
    }
}

Write-Host "`n結果: 成功 $successCount, 失敗 $errorCount" -ForegroundColor Cyan
