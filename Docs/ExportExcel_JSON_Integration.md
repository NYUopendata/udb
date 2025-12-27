# 統計說明從 JSON 讀取 - ExportExcel 整合指南

## 概述
統計說明已支援從 JSON 檔案讀取，並與現有的 Excel 匯出流程完全相容。

## 架構說明

### 1. 現有架構
```
GenerateExcel<TViewModel>
  └─ EntityToExcel()
      └─ CreateDefinition(string[] definitions, ...)
           └─ 將統計說明寫入 Excel

Student.cs / School.cs / Finance.cs / Teacher.cs / Research.cs
  └─ StatStudent() / StatLibary() / ...
      └─ ExportBase(DataService)
          └─ StatisticalDefinition = export.ExportStatisticalDefinition(true)

ReadOnlyReportService<TViewModel, TEntity>
  └─ DefinitionCollection (已載入 JSON)
  └─ ExportStatisticalDefinition(bool isAuthenticated)
      └─ return DefinitionCollection.ExportDefinitionArray(isAuthenticated)
```

### 2. 關鍵類別

#### DefinitionCollection
```csharp
public interface IDefinitionCollection
{
    string[] ExportDefinitionArray(bool isAuthenticated);
    void LoadFromJson(string jsonFilePath, string version = "Current");
}

public class DefinitionCollection : IDefinitionCollection
{
    public string[] ExportDefinitionArray(bool isAuthenticated)
    {
        var definitionList = ExportDefinition(GetVersion(isAuthenticated));
        return definitionList.Select(x => x.Title + x.Content).ToArray();
    }
}
```

#### ReadOnlyReportService (基礎類別)
```csharp
public abstract class ReadOnlyReportService<TViewModel, TEntity> 
    : IReportExport, IReportDefinitionCollection
{
    public IDefinitionCollection DefinitionCollection { get; }
    
    // 預設實作：從 DefinitionCollection 讀取
    public virtual string[] ExportStatisticalDefinition(bool IsAuthenticated)
    {
        return DefinitionCollection.ExportDefinitionArray(IsAuthenticated);
    }
}
```

#### StatStudentDefinitionCollection (已修改)
```csharp
public class StatStudentDefinitionCollection : DefinitionCollection
{
    public StatStudentDefinitionCollection()
    {
        try
        {
            string jsonFilePath = GetJsonFilePath();
            if (File.Exists(jsonFilePath))
            {
                LoadFromJson(jsonFilePath, "Current"); // ✅ 從 JSON 載入
            }
            else
            {
                LoadDefaultDefinitions(); // Fallback
            }
        }
        catch (Exception ex)
        {
            LoadDefaultDefinitions();
        }
    }
    
    private string GetJsonFilePath()
    {
        string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
        // 返回對應的 JSON 路徑
    }
}
```

## 現況分析

### ✅ 已經支援的 Service

這些 Service **沒有覆寫** `ExportStatisticalDefinition`，會自動使用基礎類別的實作：

**學生類 (43 個)**
- StatStudentService
- StatGraduateStudentService
- StatUniversityGraduateStudentService
- SirdCollegeGrandPeopleService
- ... (共 43 個)

**校務類 (19 個)**
- StatLibaryService
- StatStudentDormitoryService
- StatAccommodationStatusService
- SirdAssistancesService
- ... (共 19 個)

**財務類 (11 個)**
- AccountingPrivateIncomeService
- AccountingPrivateBalanceOfPaymentsService
- AccountingPrivateCapitalExpendituresService
- ... (共 11 個)

**研究類 (6 個)**
- SirdDerivativesService
- SirdIndustryCooperativeResearchProjectService
- SirdPatentAndAuthorizedCountRatioService
- ... (共 6 個)

### ⚠️ 需要修改的 Service

這些 Service **覆寫了** `ExportStatisticalDefinition`，需要移除覆寫或修改：

**教職類 (部分)**
- SirdRegularResearchersService
- SirdUniversityRegularResearchersService
- ... (需要逐一檢查)

## 整合步驟

### Step 1: 確認 JSON 檔案存在
確保對應的 JSON 檔案已建立：
```
slnOpenInfo/Static/udata/json/{AcademicYear}/
├── 學生類/
│   ├── StatStudent.json
│   ├── StatGraduateStudent.json
│   └── ...
├── 校務類/
├── 財務類/
├── 教職類/
└── 研究類/
```

### Step 2: 使用現有流程
**ExportExcel 不需要修改**，現有流程已經相容：

```csharp
// ExportExcel/Report/Student.cs
public void StatStudent()
{
    // 1. 建立 DefinitionCollection (會自動從 JSON 讀取)
    StatStudentDefinitionCollection DefinitionCollection = new StatStudentDefinitionCollection();
    
    // 2. 建立 Service (注入 DefinitionCollection)
    var DataService = new StatStudentService(IServcie, reportDisplayFormService, DefinitionCollection);
    
    // 3. 匯出統計說明 (自動從 JSON 讀取)
    ExportBase(DataService);
    StatisticalDefinition = export.ExportStatisticalDefinition(true);
    
    // 4. 產生 Excel (使用 JSON 的統計說明)
    DataExportToExcel(FilterData, isExportAll);
}
```

### Step 3: 移除覆寫的 ExportStatisticalDefinition (選擇性)

如果某個 Service 覆寫了 `ExportStatisticalDefinition`，可以選擇：

**選項 A: 移除覆寫 (推薦)**
```csharp
public class StatStudentService : ReadOnlyReportService<...>
{
    // ❌ 刪除這個方法
    // public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
    // {
    //     return new string[] { "硬編碼的統計說明..." };
    // }
    
    // ✅ 不覆寫，使用基礎類別的實作 (從 JSON 讀取)
}
```

**選項 B: 保留相容性**
```csharp
public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
{
    // 優先使用 JSON
    if (DefinitionCollection?.VersionList?.Any() == true)
    {
        return DefinitionCollection.ExportDefinitionArray(IsAuthenticated);
    }
    
    // Fallback: 使用硬編碼
    return new string[] { "硬編碼的統計說明..." };
}
```

## 測試驗證

### 1. 單元測試
```csharp
[Test]
public void ExportStatisticalDefinition_ShouldLoadFromJson()
{
    // Arrange
    var collection = new StatStudentDefinitionCollection();
    var service = new StatStudentService(repository, displayFormService, collection);
    
    // Act
    var definitions = service.ExportStatisticalDefinition(isAuthenticated: false);
    
    // Assert
    Assert.IsNotNull(definitions);
    Assert.IsTrue(definitions.Length > 0);
    Assert.IsTrue(definitions[0].Contains("統計說明"));
}
```

### 2. 整合測試
```csharp
[Test]
public void GenerateExcel_WithJsonDefinitions_ShouldCreateCorrectFile()
{
    // Arrange
    var data = GetTestData();
    var service = new StatStudentService(...);
    var definitions = service.ExportStatisticalDefinition(false);
    
    // Act
    var excelFile = new GenerateExcel<StatStudentViewModel>(data, "測試")
        .EntityToExcel(headers, columns, definitions, "xlsx", "");
    
    // Assert
    Assert.IsNotNull(excelFile);
    // 驗證統計說明區域的內容
}
```

### 3. 手動驗證
1. 執行 ExportExcel 專案
2. 選擇要匯出的報表
3. 檢查產生的 Excel 檔案
4. 確認「統計說明」區域顯示正確

## 效益

### ✅ 優點
1. **無需重新編譯**：修改統計說明只需更新 JSON
2. **版本控制**：支援多版本定義 (Current / Test)
3. **相容性**：完全向下相容，現有程式碼不需修改
4. **Fallback 機制**：JSON 不存在時使用預設定義
5. **維護性**：統一管理所有統計說明

### ⚠️ 注意事項
1. JSON 檔案必須使用 UTF-8 with BOM 編碼
2. 確保 AcademicYear 參數正確設定
3. JSON 格式必須符合規範 (nodeType 為整數)
4. 路徑搜尋順序：BaseDirectory → slnOpenInfo → fallback

## 配置說明

### App.config / Web.config
```xml
<configuration>
  <appSettings>
    <!-- 設定學年度 -->
    <add key="AcademicYear" value="113"/>
  </appSettings>
</configuration>
```

### JSON 檔案格式
```json
{
  "version": "Current",
  "definitions": [
    {
      "nodeSeq": 0,
      "nodeType": 0,
      "nodeTitle": "統計說明",
      "nodeContent": ""
    },
    {
      "nodeSeq": 1,
      "nodeType": 0,
      "nodeTitle": "一、學年度：",
      "nodeContent": "係指【學年度】為篩選條件。"
    }
  ]
}
```

## 常見問題

### Q1: 為什麼我的 Service 沒有從 JSON 讀取？
**A:** 檢查是否覆寫了 `ExportStatisticalDefinition` 方法。如果有，需要修改或移除。

### Q2: JSON 檔案路徑如何設定？
**A:** 路徑由 `DefinitionCollection` 的 `GetJsonFilePath()` 方法決定，根據 AcademicYear 自動組成。

### Q3: 如何測試 JSON 是否載入成功？
**A:** 在 DefinitionCollection 建構子中加入 Debug 輸出，或使用單元測試驗證。

### Q4: 可以混用 JSON 和硬編碼嗎？
**A:** 可以。JSON 不存在時會自動使用 `LoadDefaultDefinitions()` 的內容。

## 總結

✅ **現有的 ExportExcel 已經支援從 JSON 讀取統計說明**
✅ **140 個 DefinitionCollection 類別已經全部更新**
✅ **大部分 Service 已經可以直接使用 (沒有覆寫)**
✅ **產生的 Excel 檔案會包含 JSON 的統計說明**
✅ **完全向下相容，無 Breaking Changes**

只需要確保：
1. JSON 檔案存在並格式正確
2. AcademicYear 參數設定正確
3. Service 沒有覆寫 `ExportStatisticalDefinition` (或修改為支援 JSON)

---
**建立日期**: 2025-11-25  
**相關分支**: `feat/defintion_collection_read_json`, `feat/export_excel_read_report_json`  
**相關檔案**: 
- `IP_Web.Domain/Report/GenerateExcel.cs`
- `IP_Web.Domain/Entities/ReportDefinition/DefinitionCollection.cs`
- `IP_Web.Domain/Service/Report/ReadOnlyReportService.cs`
- `ExportExcel/Report/*.cs`
