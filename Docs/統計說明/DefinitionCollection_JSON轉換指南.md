# DefinitionCollection JSON 外部化轉換指南

## 📋 目錄
1. [概述](#概述)
2. [架構變更說明](#架構變更說明)
3. [轉換步驟（單一檔案）](#轉換步驟單一檔案)
4. [批次轉換步驟](#批次轉換步驟)
5. [JSON 檔案結構](#json-檔案結構)
6. [配置與部署](#配置與部署)
7. [測試與驗證](#測試與驗證)
8. [常見問題](#常見問題)

---

## 概述

### 目的
將原本寫死在 C# 程式碼中的統計定義（Definition）資料外部化到 JSON 檔案，實現：
- ✅ 定義內容可由非程式人員維護
- ✅ 支援年度切換（透過 AppSettings）
- ✅ 無需重新編譯即可更新定義
- ✅ 保留原有定義作為 fallback 機制

### 適用範圍
所有繼承自 `DefinitionCollection` 的類別，包括：
- 學生類（52 個）✅ 已完成
- 教職類（約 30 個）⏳ 待處理
- 校務類（約 25 個）⏳ 待處理
- 研究類（約 7 個）⏳ 待處理
- 財務類（約 15 個）⏳ 待處理

### 已完成進度
- **學生類**: 52/52 (100%) - 可作為參考範例

---

## 架構變更說明

### 變更前（原始架構）
```csharp
public class StatStudentDefinitionCollection : DefinitionCollection
{
    public StatStudentDefinitionCollection()
    {
        List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
        {
            new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", ""),
            new OpenDataDefinition().BuildRootNode(1, DefinitionNodeType.Root, "學年度：", "..."),
            // ... 更多定義寫死在程式碼中
        };
        AddVersion("Current", currentDefinitionList);
    }
}
```

### 變更後（JSON 外部化）
```csharp
using System.Configuration;
using System.IO;

public class StatStudentDefinitionCollection : DefinitionCollection
{
    public StatStudentDefinitionCollection()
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
            Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
            LoadDefaultDefinitions();
        }
    }

    private string GetJsonFilePath()
    {
        string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
        string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string[] possiblePaths = new[]
        {
            Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatStudent.json"),
            Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatStudent.json"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatStudent.json")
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
        // 原始定義保留在這裡作為 fallback
        List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
        {
            new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", ""),
            // ... 原始定義
        };
        AddVersion("Current", currentDefinitionList);
    }
}
```

### 核心變更點
1. **新增 using 語句**: `System.Configuration`, `System.IO`
2. **建構函式改為三層機制**: 
   - 第一層：嘗試載入 JSON
   - 第二層：檔案不存在時使用預設定義
   - 第三層：錯誤處理 fallback
3. **新增 GetJsonFilePath()**: 支援多路徑搜尋和年度切換
4. **新增 LoadDefaultDefinitions()**: 封裝原始定義

---

## 轉換步驟（單一檔案）

### Step 1: 確認基礎類別支援
確認 `DefinitionCollection.cs` 已包含以下方法：
```csharp
public void LoadFromJson(string jsonFilePath, string version)
public void ExportToJson(string version, string outputPath)
```

✅ 已完成（位於 `IP_Web.Domain.Entities\ReportDefinition\DefinitionCollection.cs`）

### Step 2: 修改目標類別

#### 2.1 添加 using 語句
在檔案開頭的 using 區塊中添加：
```csharp
using System.Configuration;
using System.IO;
```

#### 2.2 替換建構函式
**原始建構函式範例**：
```csharp
public StatStudentDefinitionCollection()
{
    List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
    {
        new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", ""),
        // ... 定義內容
    };
    AddVersion("Current", currentDefinitionList);
}
```

**替換為**：
```csharp
public StatStudentDefinitionCollection()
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
        Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
        LoadDefaultDefinitions();
    }
}
```

#### 2.3 新增 GetJsonFilePath() 方法
```csharp
private string GetJsonFilePath()
{
    string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
    
    // ⚠️ 重要：根據類別所屬類別修改第三個參數
    // 學生類 → "學生類"
    // 教職類 → "教職類"
    // 校務類 → "校務類"
    // 研究類 → "研究類"
    // 財務類 → "財務類"
    
    string[] possiblePaths = new[]
    {
        Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatStudent.json"),
        Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatStudent.json"),
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatStudent.json")
    };

    foreach (var path in possiblePaths)
    {
        string fullPath = Path.GetFullPath(path);
        if (File.Exists(fullPath)) return fullPath;
    }
    return possiblePaths[0];
}
```

**JSON 檔名規則**：
- 類別名稱去掉 `DefinitionCollection` 後綴
- 例如：`StatStudentDefinitionCollection` → `StatStudent.json`

#### 2.4 新增 LoadDefaultDefinitions() 方法
將原始建構函式的內容移到此方法：
```csharp
private void LoadDefaultDefinitions()
{
    List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
    {
        // 原始定義內容保持不變
        new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", ""),
        // ...
    };
    AddVersion("Current", currentDefinitionList);
}
```

### Step 3: 創建對應 JSON 檔案

#### 3.1 決定 JSON 檔案路徑
```
slnOpenInfo\Static\udata\json\[年度]\[類別]\[檔名].json
```

範例：
```
slnOpenInfo\Static\udata\json\113\學生類\StatStudent.json
slnOpenInfo\Static\udata\json\113\教職類\StatTeacher.json
slnOpenInfo\Static\udata\json\113\校務類\StatSchool.json
```

#### 3.2 JSON 結構範例
```json
[
  {
    "seq": 0,
    "nodeType": 0,
    "title": "統計說明",
    "content": ""
  },
  {
    "seq": 1,
    "nodeType": 0,
    "title": "學年度：",
    "content": "係指教育階段之起訖，自當年8月1日起至次年7月31日止。"
  },
  {
    "seq": 2,
    "nodeType": 0,
    "title": "設立別：",
    "content": "係指學校隸屬單位為【公立、私立】。"
  }
]
```

**帶子項目的範例**：
```json
{
  "seq": 9,
  "nodeType": 0,
  "title": "當學年度總量內核定新生招生名額(A)：",
  "content": "",
  "children": [
    {
      "seq": 10,
      "nodeType": 1,
      "title": "1.\t係指經教育部總量內核定當學年度各科系所【新生招生名額】。",
      "content": ""
    },
    {
      "seq": 11,
      "nodeType": 1,
      "title": "2.\t本欄資訊自112學年度起一般大學博士班依「大學校院博士班考試入學名額流用試辦計畫」為「核定後流用博士班」名額。",
      "content": ""
    }
  ]
}
```

**欄位說明**：
- `seq`: 序號（整數）
- `nodeType`: 節點類型（0=Root, 1=Sub）
- `title`: 標題
- `content`: 內容（可為空字串）
- `children`: 子項目陣列（選用，支援無限層巢狀）
- `attachedLink`: PDF 附件完整 URL（選用）
- `attachedName`: PDF 附件顯示名稱（選用）

#### 3.3 從 C# 轉換為 JSON

**C# 定義**：
```csharp
new OpenDataDefinition().BuildRootNode(0, DefinitionNodeType.Root, "統計說明", "")
```

**對應 JSON**：
```json
{
  "seq": 0,
  "nodeType": 0,
  "title": "統計說明",
  "content": ""
}
```

**帶 AddSubDefinition 的 C# 定義**：
```csharp
new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root, "當學年度核定名額：", "")
    .AddSubDefinition(10, DefinitionNodeType.Sub, "1. 說明一")
    .AddSubDefinition(11, DefinitionNodeType.Sub, "2. 說明二")
```

**對應 JSON**：
```json
{
  "seq": 9,
  "nodeType": 0,
  "title": "當學年度核定名額：",
  "content": "",
  "children": [
    {
      "seq": 10,
      "nodeType": 1,
      "title": "1. 說明一",
      "content": ""
    },
    {
      "seq": 11,
      "nodeType": 1,
      "title": "2. 說明二",
      "content": ""
    }
  ]
}
```

### Step 4: 驗證
1. 編譯專案確認無語法錯誤
2. 確認 JSON 檔案語法正確（使用 JSON 驗證工具）
3. 執行應用程式測試載入功能

---

## 批次轉換步驟

### 方法 1: 使用 multi_replace_string_in_file（推薦小批量）

適用於 **1-6 個檔案同時處理**。

**範例批次操作**：
```json
{
  "replacements": [
    {
      "filePath": "路徑/Class1DefinitionCollection.cs",
      "oldString": "public Class1DefinitionCollection()\n    {\n        List<IStatDefinition>",
      "newString": "public Class1DefinitionCollection()\n    {\n        try\n        {\n            string jsonFilePath = GetJsonFilePath();\n            if (File.Exists(jsonFilePath))\n            {\n                LoadFromJson(jsonFilePath, \"Current\");\n            }\n            else\n            {\n                LoadDefaultDefinitions();\n            }\n        }\n        catch (Exception ex)\n        {\n            Console.WriteLine($\"載入 JSON 定義失敗: {ex.Message}，使用預設定義。\");\n            LoadDefaultDefinitions();\n        }\n    }\n\n    private string GetJsonFilePath()\n    {\n        string academicYear = ConfigurationManager.AppSettings[\"AcademicYear\"] ?? \"113\";\n        string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;\n        string[] possiblePaths = new[]\n        {\n            Path.Combine(baseDirectory, \"Static\", \"udata\", \"json\", academicYear, \"學生類\", \"Class1.json\"),\n            Path.Combine(baseDirectory, \"..\", \"..\", \"..\", \"..\", \"slnOpenInfo\", \"Static\", \"udata\", \"json\", academicYear, \"學生類\", \"Class1.json\"),\n            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, \"..\", \"..\", \"Static\", \"udata\", \"json\", academicYear, \"學生類\", \"Class1.json\")\n        };\n\n        foreach (var path in possiblePaths)\n        {\n            string fullPath = Path.GetFullPath(path);\n            if (File.Exists(fullPath)) return fullPath;\n        }\n        return possiblePaths[0];\n    }\n\n    private void LoadDefaultDefinitions()\n    {\n        List<IStatDefinition>"
    }
  ]
}
```

### 方法 2: 使用 PowerShell 腳本（推薦大批量）

適用於 **6 個以上檔案批次處理**。

**腳本位置**：`c:\code\udb\batch_update_v2.ps1`

**使用方式**：

1. **編輯腳本**，修改 `$files` 陣列：
```powershell
$files = @(
    "StatTeacher1DefinitionCollection.cs",
    "StatTeacher2DefinitionCollection.cs",
    "StatTeacher3DefinitionCollection.cs"
    # ... 添加更多檔案
)
```

2. **修改路徑變數**：
```powershell
$basePath = "IP_Web.Domain.Teacher\ServiceLayer\StatDefinition"  # 修改為目標路徑
```

3. **執行腳本**：
```powershell
cd c:\code\udb
.\batch_update_v2.ps1
```

4. **查看結果**：
```
Starting batch update...
  [Success] StatTeacher1DefinitionCollection.cs
  [Success] StatTeacher2DefinitionCollection.cs
  [Skip] StatTeacher3DefinitionCollection.cs (already converted)
  
Batch update completed!
  Success: 2
  Skipped: 1
  Failed: 0
```

### 方法 3: 手動逐個轉換

適用於**結構特殊或需要仔細檢查的檔案**。

按照「轉換步驟（單一檔案）」的 Step 2 逐步操作。

---

## JSON 檔案結構

### 基本結構
```json
[
  {
    "seq": 序號,
    "nodeType": 節點類型,
    "title": "標題",
    "content": "內容"
  }
]
```

### 完整欄位說明

| 欄位 | 類型 | 必填 | 說明 | 範例值 |
|------|------|------|------|--------|
| `seq` | int | ✅ | 序號，決定顯示順序 | `0`, `1`, `10` |
| `nodeType` | int | ✅ | 節點類型：0=Root（主項目）, 1=Sub（子項目） | `0` 或 `1` |
| `title` | string | ✅ | 項目標題 | `"學年度："` |
| `content` | string | ✅ | 項目內容（可空） | `"係指教育階段..."` |
| `children` | array | ❌ | 子項目陣列，支援無限層巢狀 | `[{...}, {...}]` |
| `attachedLink` | string | ❌ | PDF 附件完整 URL | `"https://..."` |
| `attachedName` | string | ❌ | PDF 附件顯示名稱 | `"雙聯學制合作協議書範本.pdf"` |

### 巢狀結構範例

**單層巢狀**：
```json
{
  "seq": 5,
  "nodeType": 0,
  "title": "主項目",
  "content": "",
  "children": [
    {
      "seq": 6,
      "nodeType": 1,
      "title": "子項目 1",
      "content": "說明 1"
    },
    {
      "seq": 7,
      "nodeType": 1,
      "title": "子項目 2",
      "content": "說明 2"
    }
  ]
}
```

**多層巢狀**：
```json
{
  "seq": 5,
  "nodeType": 0,
  "title": "主項目",
  "content": "",
  "children": [
    {
      "seq": 6,
      "nodeType": 1,
      "title": "子項目 1",
      "content": "",
      "children": [
        {
          "seq": 7,
          "nodeType": 1,
          "title": "子子項目 1-1",
          "content": "詳細說明"
        }
      ]
    }
  ]
}
```

### PDF 附件範例
```json
{
  "seq": 14,
  "nodeType": 0,
  "title": "雙聯學制合作協議書：",
  "content": "",
  "attachedLink": "https://ulist.moe.gov.tw/Upload/定義說明/雙聯學制合作協議書範本.pdf",
  "attachedName": "雙聯學制合作協議書範本.pdf",
  "children": [
    {
      "seq": 15,
      "nodeType": 1,
      "title": "係指【雙聯學制合作協議書】範本。",
      "content": ""
    }
  ]
}
```

### 特殊內容處理

**OpenDataShardDefinition 常數替換**：
```csharp
// C# 中的常數引用
OpenDataShardDefinition.AcademicYearDescription
```
```json
// JSON 中展開為完整文字
"content": "係指教育階段之起訖，自當年8月1日起至次年7月31日止(如109學年度係指109年8月1日至110年7月31日止)。"
```

**常見常數對照表**：
| C# 常數 | JSON 內容 |
|---------|-----------|
| `OpenDataShardDefinition.AcademicYearDescription` | `"係指教育階段之起訖，自當年8月1日起至次年7月31日止(如109學年度係指109年8月1日至110年7月31日止)。"` |
| `OpenDataShardDefinition.BuildTypeDescription` | `"係指學校隸屬單位為【公立、私立】。"` |
| `OpenDataShardDefinition.UniversityTypeDescription` | `"係指學校隸屬單位為【一般大學、技專校院】。"` |
| `OpenDataShardDefinition.UniversityNameDescription` | `"係指該學校之名稱。"` |

---

## 配置與部署

### Web.config 配置

**添加 AcademicYear 設定**：
```xml
<configuration>
  <appSettings>
    <add key="AcademicYear" value="113" />
  </appSettings>
</configuration>
```

**年度切換方式**：
1. 修改 `Web.config` 中的 `AcademicYear` 值
2. 重啟應用程式
3. 系統自動載入對應年度的 JSON 檔案

**範例**：
- `113` → 載入 `json/113/學生類/*.json`
- `114` → 載入 `json/114/學生類/*.json`

### 目錄結構

**標準結構**：
```
slnOpenInfo/
└── Static/
    └── udata/
        └── json/
            ├── 113/              ← 113 學年度
            │   ├── 學生類/
            │   │   ├── StatStudent.json
            │   │   ├── StatGraduateStudent.json
            │   │   └── ...
            │   ├── 教職類/
            │   │   ├── StatTeacher.json
            │   │   └── ...
            │   ├── 校務類/
            │   ├── 研究類/
            │   └── 財務類/
            └── 114/              ← 114 學年度（未來）
                ├── 學生類/
                ├── 教職類/
                └── ...
```

### 部署檢查清單

部署前確認：
- [ ] JSON 檔案編碼為 UTF-8
- [ ] JSON 語法正確（無逗號、括號錯誤）
- [ ] 檔案路徑符合年度/類別結構
- [ ] Web.config 包含 AcademicYear 設定
- [ ] 所有修改的 C# 檔案已編譯通過

---

## 測試與驗證

### 單元測試檢查項目

1. **JSON 載入測試**
```csharp
[Test]
public void TestJsonLoading()
{
    var collection = new StatStudentDefinitionCollection();
    var definitions = collection.GetVersion("Current");
    
    Assert.IsNotNull(definitions);
    Assert.IsTrue(definitions.Count > 0);
}
```

2. **Fallback 測試**
```csharp
[Test]
public void TestFallbackWhenJsonMissing()
{
    // 暫時移除 JSON 檔案
    // 確認系統使用 LoadDefaultDefinitions()
}
```

3. **年度切換測試**
```csharp
[Test]
public void TestAcademicYearSwitch()
{
    // 修改 AppSettings["AcademicYear"]
    // 確認載入對應年度的 JSON
}
```

### 手動測試步驟

1. **正常載入測試**：
   - 確保 JSON 檔案存在
   - 執行應用程式
   - 檢查定義是否正確顯示

2. **Fallback 測試**：
   - 暫時移除 JSON 檔案
   - 執行應用程式
   - 確認系統使用預設定義（不報錯）

3. **錯誤處理測試**：
   - 故意破壞 JSON 語法
   - 執行應用程式
   - 確認 Console 顯示錯誤訊息並使用預設定義

4. **年度切換測試**：
   - 修改 `Web.config` 的 `AcademicYear`
   - 重啟應用程式
   - 確認載入對應年度的 JSON

### 驗證工具

**JSON 語法驗證**：
- 線上工具：https://jsonlint.com/
- VS Code 擴充套件：JSON Tools
- PowerShell 驗證：
```powershell
$json = Get-Content "path/to/file.json" -Raw
$json | ConvertFrom-Json
# 如果無錯誤則語法正確
```

---

## 常見問題

### Q1: 如何處理不同類別（學生類、教職類等）？

**答**：修改 `GetJsonFilePath()` 方法中的類別名稱。

```csharp
// 學生類
Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "FileName.json")

// 教職類
Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類", "FileName.json")

// 校務類
Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "FileName.json")
```

### Q2: 如何處理包含 AddSubDefinition 的定義？

**答**：使用 `children` 陣列。

**C# 原始碼**：
```csharp
new OpenDataDefinition().BuildRootNode(5, DefinitionNodeType.Root, "標題", "")
    .AddSubDefinition(6, DefinitionNodeType.Sub, "子項 1")
    .AddSubDefinition(7, DefinitionNodeType.Sub, "子項 2")
```

**對應 JSON**：
```json
{
  "seq": 5,
  "nodeType": 0,
  "title": "標題",
  "content": "",
  "children": [
    {"seq": 6, "nodeType": 1, "title": "子項 1", "content": ""},
    {"seq": 7, "nodeType": 1, "title": "子項 2", "content": ""}
  ]
}
```

### Q3: JSON 檔案找不到會怎樣？

**答**：系統會自動使用 `LoadDefaultDefinitions()` 中的預設定義，不會報錯或中斷服務。

**執行流程**：
1. 嘗試載入 JSON → **失敗**
2. `File.Exists()` 返回 `false`
3. 執行 `LoadDefaultDefinitions()`
4. 使用原始寫死的定義

### Q4: 如何處理 PDF 附件？

**答**：使用 `attachedLink` 和 `attachedName` 欄位。

```json
{
  "seq": 14,
  "nodeType": 0,
  "title": "雙聯學制合作協議書：",
  "content": "",
  "attachedLink": "https://ulist.moe.gov.tw/Upload/定義說明/雙聯學制合作協議書範本.pdf",
  "attachedName": "雙聯學制合作協議書範本.pdf"
}
```

**注意**：
- `attachedLink` 必須是完整 URL（不是常數引用）
- `attachedName` 是顯示給使用者的檔名

### Q5: 如何處理 OpenDataShardDefinition 常數？

**答**：在 JSON 中展開為完整文字。

**不要這樣寫**：
```json
{
  "content": "OpenDataShardDefinition.AcademicYearDescription"  // ❌ 錯誤
}
```

**要這樣寫**：
```json
{
  "content": "係指教育階段之起訖，自當年8月1日起至次年7月31日止(如109學年度係指109年8月1日至110年7月31日止)。"  // ✅ 正確
}
```

### Q6: 編碼問題（亂碼）如何解決？

**答**：確保 JSON 檔案以 UTF-8 編碼儲存。

**檢查方式**（PowerShell）：
```powershell
$content = Get-Content "path/to/file.json" -Encoding UTF8
$content
```

**修正方式**（PowerShell）：
```powershell
$content = Get-Content "path/to/file.json" -Raw
[System.IO.File]::WriteAllText("path/to/file.json", $content, [System.Text.Encoding]::UTF8)
```

### Q7: 批次轉換後如何驗證？

**答**：使用 grep 搜尋檢查。

```powershell
# 檢查是否所有檔案都包含 LoadFromJson
grep -r "LoadFromJson" IP_Web.Domain.Student/ServiceLayer/StatDefinition/

# 檢查是否所有檔案都添加了 using System.Configuration
grep -r "using System.Configuration" IP_Web.Domain.Student/ServiceLayer/StatDefinition/
```

### Q8: 如何從現有類別快速生成 JSON？

**答**：可使用 `DefinitionCollection` 的 `ExportToJson()` 方法。

```csharp
var collection = new StatStudentDefinitionCollection();
collection.ExportToJson("Current", @"c:\temp\StatStudent.json");
```

這會將當前定義匯出為 JSON 檔案，作為編輯的起點。

### Q9: 轉換時遇到編譯錯誤怎麼辦？

**常見錯誤與解決方案**：

| 錯誤訊息 | 原因 | 解決方案 |
|----------|------|----------|
| `ConfigurationManager` 不存在 | 缺少 using 語句 | 添加 `using System.Configuration;` |
| `File` 不存在 | 缺少 using 語句 | 添加 `using System.IO;` |
| 找不到 `LoadFromJson` 方法 | 基礎類別未更新 | 確認 `DefinitionCollection.cs` 包含此方法 |

### Q10: 如何批次驗證所有 JSON 語法？

**PowerShell 腳本**：
```powershell
$jsonFiles = Get-ChildItem -Path "slnOpenInfo\Static\udata\json" -Filter "*.json" -Recurse

foreach ($file in $jsonFiles) {
    try {
        $content = Get-Content $file.FullName -Raw -Encoding UTF8
        $content | ConvertFrom-Json | Out-Null
        Write-Host "✓ $($file.Name)" -ForegroundColor Green
    }
    catch {
        Write-Host "✗ $($file.Name): $($_.Exception.Message)" -ForegroundColor Red
    }
}
```

---

## 參考資源

### 已完成範例（學生類）
所有學生類 DefinitionCollection 已完成轉換，可作為參考：

**代碼範例**：
- `IP_Web.Domain.Student\ServiceLayer\StatDefinition\StatStudentDefinitionCollection.cs`
- `IP_Web.Domain.Student\ServiceLayer\StatDefinition\SirdJointDualDegreeStudent108DefinitionCollection.cs`
- 更多範例：52 個學生類檔案

**JSON 範例**：
- `slnOpenInfo\Static\udata\json\113\學生類\StatStudent.json`
- `slnOpenInfo\Static\udata\json\113\學生類\SirdJointDualDegreeStudent108.json`
- 更多範例：已創建 7+ 個 JSON 檔案

### 相關檔案位置

| 項目 | 路徑 |
|------|------|
| 基礎類別 | `IP_Web.Domain.Entities\ReportDefinition\DefinitionCollection.cs` |
| 學生類定義 | `IP_Web.Domain.Student\ServiceLayer\StatDefinition\*.cs` |
| 教職類定義 | `IP_Web.Domain.Teacher\ServiceLayer\StatDefinition\*.cs` |
| JSON 檔案 | `slnOpenInfo\Static\udata\json\[年度]\[類別]\*.json` |
| 批次腳本 | `c:\code\udb\batch_update_v2.ps1` |

### Git 分支資訊
- **當前分支**: `feat/defintion_collection_read_json`
- **基礎分支**: `master`

---

## 下一步行動

### 待處理類別優先順序

1. **教職類** (~30 個類別) - 高優先級
   - 路徑：`IP_Web.Domain.Teacher\ServiceLayer\StatDefinition\`
   - JSON 路徑：`slnOpenInfo\Static\udata\json\113\教職類\`

2. **校務類** (~25 個類別) - 中優先級
   - 路徑：`IP_Web.Domain.School\ServiceLayer\StatDefinition\`
   - JSON 路徑：`slnOpenInfo\Static\udata\json\113\校務類\`

3. **財務類** (~15 個類別) - 中優先級
   - 路徑：`IP_Web.Domain.Finance\ServiceLayer\StatDefinition\`
   - JSON 路徑：`slnOpenInfo\Static\udata\json\113\財務類\`

4. **研究類** (~7 個類別) - 較低優先級
   - 路徑：`IP_Web.Domain.Research\ServiceLayer\StatDefinition\`
   - JSON 路徑：`slnOpenInfo\Static\udata\json\113\研究類\`

### 建議工作流程

1. **準備階段**
   - 列出目標類別清單
   - 創建目標 JSON 目錄
   - 備份原始程式碼

2. **批次轉換**（推薦用 PowerShell）
   - 修改 `batch_update_v2.ps1` 腳本
   - 執行批次轉換
   - 驗證轉換結果

3. **JSON 創建**
   - 使用 `ExportToJson()` 匯出範本
   - 手動調整和補充內容
   - 驗證 JSON 語法

4. **測試驗證**
   - 編譯專案
   - 執行單元測試
   - 手動測試關鍵功能

5. **提交程式碼**
   - Commit 程式碼變更
   - Commit JSON 檔案
   - Push 到分支

---

## 版本歷史

| 版本 | 日期 | 變更內容 | 作者 |
|------|------|----------|------|
| 1.0 | 2025-11-19 | 初版，完成學生類 52 個檔案轉換 | GitHub Copilot |

---

## 聯絡與支援

如有問題或建議，請：
- 參考本文件「常見問題」章節
- 查看學生類已完成的範例程式碼
- 檢查 `DefinitionCollection.cs` 基礎類別實作

---

**📌 重要提醒**：
1. 轉換前務必備份原始程式碼
2. 確認基礎類別 `DefinitionCollection` 已包含 JSON 支援
3. JSON 檔案必須使用 UTF-8 編碼
4. 保留 `LoadDefaultDefinitions()` 作為 fallback 機制
5. 測試年度切換功能確保運作正常

**✅ 學生類已 100% 完成，可直接參考！**
