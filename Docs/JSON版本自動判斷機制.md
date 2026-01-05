# JSON 版本自動判斷機制

## 問題背景

原本的設計：
- JSON 檔案中有 `"version": "Test"` 或 `"version": "Current"` 欄位
- 系統根據 JSON 中的 version 欄位來決定載入到哪個版本

改進後的設計：
- JSON 檔案已按資料夾結構區分（如 `114/`、`113/`）
- JSON 中的 `version` 欄位已不再需要

## 解決方案

### 1. LoadFromJson 方法改進

`DefinitionCollection.LoadFromJson()` 方法現在支援**自動版本判斷**：

```csharp
// 不指定版本參數時，會根據檔案路徑自動判斷
collection.LoadFromJson(jsonFilePath);

// 也可以明確指定版本，會覆蓋自動判斷
collection.LoadFromJson(jsonFilePath, "Current");
```

### 2. 自動判斷規則

#### DetermineVersionFromPath 方法邏輯：

1. 讀取 `Web.config` 中的兩個設定：
   - `TestAcademicYear` - 後台測試用的學年度資料夾
   - `CurrentAcademicYear` - 前台正式用的學年度資料夾

2. 檢查 JSON 檔案路徑：
   - 如果路徑包含 `\{TestAcademicYear}\` → 載入為 **"Test"** 版本
   - 如果路徑包含 `\{CurrentAcademicYear}\` → 載入為 **"Current"** 版本
   - 其他情況 → 預設為 **"Current"** 版本

**Web.config 設定範例：**
```xml
<appSettings>
    <add key="CurrentAcademicYear" value="113" />
    <add key="TestAcademicYear" value="114" />
</appSettings>
```

**路徑判斷結果：**
- `\114\學生類\StatStudent.json` → 自動判斷為 **"Test"** 版本 ✅
- `\113\學生類\StatStudent.json` → 自動判斷為 **"Current"** 版本 ✅
- `\112\學生類\StatStudent.json` → 預設為 **"Current"** 版本 ✅

### 3. 後台登入行為

後台登入用戶透過 `GetVersion(bool isAuthenticated)` 方法取得定義：

```csharp
public List<IStatDefinition> GetVersion(bool isAuthenticated)
{
    string version = "Current";
    if (isAuthenticated)
        if (_versionList.Keys.Contains("Test"))
            version = "Test";
    return _versionList.TryGetValue(version, out var definitions) 
        ? definitions 
        : new List<IStatDefinition>();
}
```

**流程：**
1. 後台用戶登入 (`isAuthenticated = true`)
2. 系統嘗試取得 "Test" 版本
3. 因為 `TestAcademicYear=114` 資料夾的 JSON 被載入為 "Test" 版本 → ✅ 正常顯示

### 4. 前台用戶行為

前台未登入用戶：
1. `isAuthenticated = false`
2. 系統取得 "Current" 版本
3. 因為 `CurrentAcademicYear=113` 資料夾的 JSON 被載入為 "Current" 版本 → ✅ 正常顯示

## 重要特性

### ✅ 忽略 JSON 中的 version 欄位

即使 JSON 檔案中包含 `"version": "Test"`，系統也**完全忽略**此欄位，改用路徑判斷或參數指定。

### ✅ 向後相容

所有現有的程式碼都可以正常運作：
- `LoadFromJson(path)` - 使用自動判斷
- `LoadFromJson(path, "Current")` - 明確指定版本
- `LoadFromJson(path, "Test")` - 明確指定版本

### ✅ 彈性配置

透過修改 `Web.config` 中的 `AcademicYear` 值，可以控制版本判斷邏輯。

## 升級到下一學年度

當 115 學年度資料準備好後，只需修改 `Web.config`：

### 情境 1：115 進入測試階段
```xml
<add key="CurrentAcademicYear" value="113" />
<add key="TestAcademicYear" value="115" />
```
- 前台用戶看 113 資料
- 後台用戶看 115 測試資料

### 情境 2：114 正式上線，115 進入測試
```xml
<add key="CurrentAcademicYear" value="114" />
<add key="TestAcademicYear" value="115" />
```
- 前台用戶看 114 正式資料
- 後台用戶看 115 測試資料

**完全不需要修改任何程式碼！**

## 測試驗證

執行測試程式：
```bash
c:\code\udb\tests\TestVersionLoading.exe
```

測試項目：
1. 114 資料夾 JSON → 自動載入為 "Test"
2. 113 資料夾 JSON → 自動載入為 "Current"
3. 明確指定版本 → 覆蓋自動判斷

## 程式碼位置

- **核心邏輯**: `IP_Web.Domain\Entities\ReportDefinition\DefinitionCollection.cs`
  - `LoadFromJson()` 方法
  - `DetermineVersionFromPath()` 方法
  - `LoadFromJsonString()` 方法
  
- **配置檔**: `slnOpenInfo\Web.config`
  ```xml
  <add key="CurrentAcademicYear" value="113" />
  <add key="TestAcademicYear" value="114" />
  ```

## 總結

✅ **前台正常**：讀取 `CurrentAcademicYear` 設定的資料夾（預設 113）的 "Current" 版本  
✅ **後台正常**：讀取 `TestAcademicYear` 設定的資料夾（預設 114）的 "Test" 版本  
✅ **不需要 JSON 中的 version 欄位**  
✅ **升級學年度只需改 Web.config 兩個設定值**  
✅ **配置清楚明確**：一眼就知道前後台各讀哪個資料夾  
