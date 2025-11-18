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

## 注意事項

1. JSON 檔案必須使用 UTF-8 編碼
2. `children` 欄位可以為空陣列 `[]`，但不能省略
3. `nodeType` 必須是有效的整數值（0=Root, 1=Sub）
4. `seq` 用於排序，建議按順序編號
5. 載入相同版本會拋出錯誤，請確保版本名稱唯一
