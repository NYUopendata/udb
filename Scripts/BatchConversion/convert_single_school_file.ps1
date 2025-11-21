# School Class Conversion Script - Single File Processor
# Usage: .\convert_single_school_file.ps1 -FilePath "path/to/file.cs" -JsonFileName "filename.json"

param(
    [Parameter(Mandatory=$true)]
    [string]$FilePath,
    
    [Parameter(Mandatory=$true)]
    [string]$JsonFileName
)

$content = [System.IO.File]::ReadAllText($FilePath)

# Check if already converted
if ($content -match 'LoadFromJson') {
    Write-Host "File already converted: $FilePath" -ForegroundColor Yellow
    exit 0
}

# Add using statements if not present
if ($content -notmatch 'using System\.Configuration;') {
    $content = $content -replace '(using System;)', "`$1`r`nusing System.Configuration;`r`nusing System.IO;"
}

# Extract the constructor content
if ($content -match '(?s)public \w+\(\)\s*\{(.*?)\n\s+\}') {
    $constructorContent = $matches[1]
    
    # Build new constructor
    $newConstructor = @"
public $([System.IO.Path]::GetFileNameWithoutExtension($FilePath))()
        {
            try
            {
                // 從 JSON 檔案載入定義
                string jsonFilePath = GetJsonFilePath();
                
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    // 如果 JSON 檔案不存在，使用預設的硬編碼定義
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                // 發生錯誤時使用預設定義
                Console.WriteLine(`$"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
                LoadDefaultDefinitions();
            }
        }

        /// <summary>
        /// 取得 JSON 檔案路徑
        /// </summary>
        private string GetJsonFilePath()
        {
            // 從 AppSettings 或環境變數取得年度，預設為 113
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            
            // 取得當前執行目錄
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            
            // 嘗試多個可能的路徑
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "$JsonFileName"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "$JsonFileName"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "$JsonFileName")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            // 如果都找不到，返回第一個路徑（會在後續處理中使用預設定義）
            return possiblePaths[0];
        }

        /// <summary>
        /// 載入預設的硬編碼定義（作為備用方案）
        /// </summary>
        private void LoadDefaultDefinitions()
        {$constructorContent
        }
"@
    
    # Replace the old constructor
    $content = $content -replace '(?s)public \w+\(\)\s*\{.*?\n\s+\}', $newConstructor
    
    # Write back with UTF-8 encoding
    [System.IO.File]::WriteAllText($FilePath, $content, [System.Text.Encoding]::UTF8)
    
    Write-Host "Successfully converted: $FilePath" -ForegroundColor Green
} else {
    Write-Host "Could not find constructor in: $FilePath" -ForegroundColor Red
    exit 1
}
