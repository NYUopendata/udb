param($csFile, $jsonFile, $category)

$content = Get-Content $csFile -Raw -Encoding UTF8

# 提取 LoadDefaultDefinitions 方法內容
if ($content -match '(?s)private void LoadDefaultDefinitions\(\).*?\{(.*?)AddVersion') {
    $defContent = $matches[1]
    
    # 解析定義並生成 JSON
    Write-Output "處理: $csFile -> $jsonFile"
    
    # 這裡需要更複雜的解析邏輯
    # 暫時先輸出確認
    Write-Output "找到定義內容"
}
