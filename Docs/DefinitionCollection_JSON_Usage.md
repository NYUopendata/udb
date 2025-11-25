# DefinitionCollection JSON 使用說明

## 概述

`DefinitionCollection` 類別現在支援從 JSON 檔案載入統計定義，以及將定義匯出為 JSON 檔案。

## JSON 結構範例

```json
[
  {
    "seq": 0,
    "nodeType": 0,
    "title": "統計說明",
    "content": " ",
    "attachedLink": null,
    "attachedName": null,
    "entityId": "統計說明",
    "faterNode": null,
    "children": []
  },
  {
    "seq": 1,
    "nodeType": 0,
    "title": "學年度[歷史資料]：",
    "content": "係指統計至前一學年度之歷史資料。",
    "attachedLink": null,
    "attachedName": null,
    "entityId": "學年度[歷史資料]：",
    "faterNode": null,
    "children": []
  },
  {
    "seq": 2,
    "nodeType": 1,
    "title": "設立別：",
    "content": "包括公立、私立。",
    "attachedLink": null,
    "attachedName": null,
    "entityId": "設立別：",
    "faterNode": null,
    "children": [
      {
        "seq": 3,
        "nodeType": 1,
        "title": "公立",
        "content": "係指公立學校",
        "attachedLink": null,
        "attachedName": null,
        "entityId": "公立",
        "faterNode": "設立別：",
        "children": []
      }
    ]
  }
]
```

## 欄位說明

- **seq**: 序號（整數）
- **nodeType**: 節點類型
  - `0` = Root（根節點）
  - `1` = Sub（子節點）
- **title**: 標題
- **content**: 內容說明
- **attachedLink**: 附件連結（選填）
- **attachedName**: 附件名稱（選填）
- **entityId**: 實體 ID（通常與 title 相同）
- **faterNode**: 父節點名稱（選填）
- **children**: 子定義陣列（可為空陣列）

## 使用方法

### 1. 從 JSON 檔案載入定義

```csharp
// 建立 DefinitionCollection 實例
var definitionCollection = new DefinitionCollection();

// 從 JSON 檔案載入（使用預設版本 "Current"）
definitionCollection.LoadFromJson(@"C:\path\to\definitions.json");

// 或指定版本名稱
definitionCollection.LoadFromJson(@"C:\path\to\test-definitions.json", "Test");

// 取得載入的定義
var currentDefinitions = definitionCollection.GetVersion("Current");
```

### 2. 從 JSON 字串載入定義

```csharp
var definitionCollection = new DefinitionCollection();

string jsonContent = @"[
  {
    ""seq"": 0,
    ""nodeType"": 0,
    ""title"": ""統計說明"",
    ""content"": "" ""
  }
]";

definitionCollection.LoadFromJsonString(jsonContent, "Current");
```

### 3. 匯出定義為 JSON 檔案

```csharp
var definitionCollection = new SirdCollegeGrandPeopleDefinitionCollection();

// 匯出 "Current" 版本的定義到 JSON 檔案
definitionCollection.ExportToJson("Current", @"C:\output\definitions.json");
```

### 4. 在繼承類別中使用

您可以在繼承 `DefinitionCollection` 的類別中混合使用硬編碼和 JSON 載入：

```csharp
public class MyDefinitionCollection : DefinitionCollection
{
    public MyDefinitionCollection()
    {
        // 方式 1: 傳統硬編碼方式
        List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
        {
            new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", " ")
        };
        AddVersion("Current", currentDefinitionList);

        // 方式 2: 從 JSON 載入
        try
        {
            LoadFromJson(@".\Definitions\test-definitions.json", "Test");
        }
        catch (Exception ex)
        {
            // 處理錯誤
            Console.WriteLine($"載入 JSON 失敗: {ex.Message}");
        }
    }
}
```

## 完整範例

```csharp
using IP_Web.Domain.Entities.ReportDefinition;
using System;

public class Example
{
    public void DemoUsage()
    {
        // 建立實例
        var collection = new DefinitionCollection();

        // 從 JSON 載入
        collection.LoadFromJson(@"C:\definitions\student-report.json", "Current");
        collection.LoadFromJson(@"C:\definitions\teacher-report.json", "Teacher");

        // 取得定義
        var studentDefs = collection.GetVersion("Current");
        var teacherDefs = collection.GetVersion("Teacher");

        // 匯出為字串陣列
        string[] definitionArray = collection.ExportDefinitionArray(isAuthenticated: false);

        // 匯出回 JSON 檔案
        collection.ExportToJson("Current", @"C:\output\exported-definitions.json");
    }
}
```

## 錯誤處理

載入 JSON 時可能會拋出以下例外：

- `FileNotFoundException`: 找不到指定的 JSON 檔案
- `ArgumentException`: JSON 內容無效或為空
- `JsonException`: JSON 格式錯誤

建議使用 try-catch 處理這些例外：

```csharp
try
{
    definitionCollection.LoadFromJson(jsonFilePath);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"檔案不存在: {ex.Message}");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"JSON 內容錯誤: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"JSON 格式錯誤: {ex.Message}");
}
```

## 大量 JSON 生成時的 Timeout 問題

### 問題說明

在使用 AI 助手（如 GitHub Copilot）批次生成大量 JSON 定義檔案時，可能會遇到以下問題：

1. **Token 限制達到上限**
   - AI 助手在單一對話中處理大量檔案時，會累積使用大量 token
   - 當 token 使用量接近限制時，系統會自動進行對話摘要
   - 摘要過程可能導致操作中斷

2. **處理時間過長**
   - 同時讀取和生成多個複雜的 JSON 檔案需要較長時間
   - 可能觸發系統的 timeout 機制
   - 導致部分檔案未完成生成

3. **記憶體和上下文限制**
   - 大量檔案內容同時載入會佔用大量上下文空間
   - 影響 AI 助手的回應品質和準確性

### 最佳實踐：批次處理策略

為避免上述問題，建議採用**小批次逐步處理**的方式：

#### ✅ 推薦做法

```
批次 1: 讀取 4-5 個 C# 檔案 → 生成 4-5 個 JSON 檔案
批次 2: 讀取下 4-5 個 C# 檔案 → 生成下 4-5 個 JSON 檔案
批次 3: 繼續...直到全部完成
```

#### 具體步驟

1. **分批讀取來源檔案**
   ```
   第 1 批：檔案 1-5
   第 2 批：檔案 6-10
   第 3 批：檔案 11-15
   ...以此類推
   ```

2. **每批完成後驗證**
   - 確認生成的 JSON 檔案格式正確
   - 檢查檔案是否成功建立
   - 驗證編碼為 UTF-8 without BOM

3. **追蹤進度**
   - 記錄已完成的檔案清單
   - 明確標示剩餘待處理檔案
   - 避免重複處理

#### ❌ 避免做法

```
❌ 一次讀取 20+ 個檔案
❌ 連續執行大量操作不停頓
❌ 不追蹤進度盲目執行
```

### 實際案例

在本專案的 JSON 生成過程中：

```
總計：133 個檔案需要生成
策略：每批處理 5-6 個檔案

第 1 天：完成 94 個檔案（教職類、財務類、研究類部分完成）
第 2 天：
  - 批次 1：完成校務類 11 個檔案
  - 批次 2：完成學生類 18 個檔案  
  - 批次 3：完成學生類剩餘 5 個檔案
  - 批次 4：完成最後 6 個檔案

✅ 總計用 2 天完成全部 133 個檔案，無中斷問題
```

### Token 使用監控

系統會在接近限制時顯示警告：

```
Token usage: 77,741 tokens consumed (接近 80K 里程碑)
```

當看到此類警告時：
1. 立即完成當前批次
2. 讓系統進行對話摘要
3. 摘要完成後繼續下一批次

### 錯誤恢復

如果過程中發生中斷：

1. **檢查已完成的檔案**
   ```powershell
   Get-ChildItem ".\slnOpenInfo\Static\udata\json\113\*\*.json" | Measure-Object
   ```

2. **識別缺失的檔案**
   ```powershell
   # 比對 C# 來源和 JSON 檔案
   $csFiles = Get-ChildItem "*DefinitionCollection.cs" -Recurse
   $jsonFiles = Get-ChildItem "*.json" -Recurse
   ```

3. **從中斷處繼續**
   - 明確告知 AI 助手從哪個檔案開始
   - 提供剩餘檔案清單
   - 繼續使用小批次策略

## 注意事項

1. JSON 檔案必須使用 UTF-8 編碼（without BOM）
2. `children` 欄位可以為空陣列 `[]`，但不能省略
3. `nodeType` 必須是有效的整數值（0=Root, 1=Sub, 2=SelectedSub）
4. `seq` 用於排序，建議按順序編號
5. 載入相同版本會拋出錯誤，請確保版本名稱唯一
6. **大量生成時務必採用批次處理策略，避免 timeout 問題**
