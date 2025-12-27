# Web.config 學年度設定說明

## 必要的設定項目

在 `slnOpenInfo\Web.config` 的 `<appSettings>` 區段中，需要設定兩個學年度參數：

```xml
<appSettings>
    <!-- 前台正式版本使用的學年度資料夾 -->
    <add key="CurrentAcademicYear" value="113" />
    
    <!-- 後台測試版本使用的學年度資料夾 -->
    <add key="TestAcademicYear" value="114" />
</appSettings>
```

## 設定說明

### CurrentAcademicYear
- **用途**：前台（未登入用戶）顯示的正式資料
- **對應資料夾**：`slnOpenInfo\Static\udata\json\{CurrentAcademicYear}\`
- **載入版本**：`"Current"`
- **範例**：value="113" 表示前台讀取 `\113\` 資料夾

### TestAcademicYear
- **用途**：後台（已登入用戶）顯示的測試資料
- **對應資料夾**：`slnOpenInfo\Static\udata\json\{TestAcademicYear}\`
- **載入版本**：`"Test"`
- **範例**：value="114" 表示後台讀取 `\114\` 資料夾

## 使用情境

### 情境 1：當前狀態（114 學年度測試中）
```xml
<add key="CurrentAcademicYear" value="113" />
<add key="TestAcademicYear" value="114" />
```
- 前台：顯示 113 學年度正式資料
- 後台：顯示 114 學年度測試資料（供驗證）

### 情境 2：114 正式上線
```xml
<add key="CurrentAcademicYear" value="114" />
<add key="TestAcademicYear" value="114" />
```
- 前台：顯示 114 學年度正式資料
- 後台：也顯示 114 學年度資料（已無測試資料）

### 情境 3：114 上線 + 115 開始測試
```xml
<add key="CurrentAcademicYear" value="114" />
<add key="TestAcademicYear" value="115" />
```
- 前台：顯示 114 學年度正式資料
- 後台：顯示 115 學年度測試資料（新一輪測試）

### 情境 4：保持 113 正式版，同時測試 115
```xml
<add key="CurrentAcademicYear" value="113" />
<add key="TestAcademicYear" value="115" />
```
- 前台：顯示 113 學年度正式資料
- 後台：顯示 115 學年度測試資料（跳過 114）

## 資料夾結構

確保對應的資料夾存在：

```
slnOpenInfo\Static\udata\json\
├── 113\              ← CurrentAcademicYear
│   ├── 學生類\
│   ├── 教職類\
│   ├── 財務類\
│   └── ...
├── 114\              ← TestAcademicYear
│   ├── 學生類\
│   ├── 教職類\
│   ├── 財務類\
│   └── ...
└── 115\              ← 未來的 TestAcademicYear
    └── ...
```

## 驗證設定

修改 Web.config 後：

1. **重新啟動應用程式**（IIS 或 Development Server）
2. **前台測試**：開啟前台頁面，檢查顯示的是否為 CurrentAcademicYear 的資料
3. **後台測試**：登入後台，檢查顯示的是否為 TestAcademicYear 的資料

## 注意事項

1. **兩個設定值可以相同**：如果沒有測試資料，可設為同一個學年度
2. **必須有對應資料夾**：設定的學年度資料夾必須存在且包含 JSON 檔案
3. **需要重啟應用程式**：修改 Web.config 後需要重新啟動應用程式才會生效
4. **不影響程式碼**：切換學年度完全不需要修改任何 C# 程式碼

## 相關文件

- [JSON版本自動判斷機制.md](./JSON版本自動判斷機制.md) - 詳細技術說明
- [DefinitionCollection.cs](../IP_Web.Domain/Entities/ReportDefinition/DefinitionCollection.cs) - 核心實作
