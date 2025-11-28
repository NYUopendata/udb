# 校務評鑑報表匯出工具

本工具用於從資料庫查詢校務評鑑資料並匯出為 Excel 檔案，支援按學校分類匯出和統合報表匯出。

## 功能特色

- 🏫 **按學校類型智能匯出**：自動識別一般大學和技專校院，匯出對應的評鑑報表
- 📊 **動態表頭對應**：從 `SBR_REPORT_DISPLAY_FORM` 資料表動態載入表頭定義
- 🗂️ **中文檔名**：使用中文報表名稱作為檔案名稱，清楚易讀
- 🌐 **網路路徑匯出**：支援匯出到指定的網路共享路徑
- 📅 **日期自動化**：路徑中的日期變數 `{yyyyMMdd}` 自動替換為當前日期
- 📈 **統計說明整合**：自動載入並加入統計說明到 Excel 檔案

## 支援的評鑑報表

### 一般大學（3張報表）
- **大學校院校務評鑑第一週期(100年)認可結果**
- **大學校院校務評鑑第二週期(106至107年)認可結果**
- **大學校院校務評鑑第三週期(112至114年)評鑑認可結果**

### 技專校院（2張報表）
- **技專校院校務評鑑新週期-第一週期(108至112學年度)評鑑結果**
- **技專校院校務評鑑新週期-第二週期(113至117學年度)評鑑結果**

## 檔案結構

```
evaluation_university.py    # 主程式：按學校匯出校務評鑑報表
evaluation.py               # 原始程式：統合校務評鑑報表匯出
config.env                  # 配置檔案
db_service.py               # 資料庫服務
excel_generator.py          # Excel 生成器
```

## 配置設定

在 `config.env` 中設定：

```env
# 資料庫配置
DATABASE_SERVER=140.125.243.100
IP_DATABASE=IP_114_PRODUCTION
HEIP_DATABASE=HEIP_114_PRODUCTION
DATABASE_USERNAME=loyc
DATABASE_PASSWORD=qwer%TGB

# 匯出路徑設定
EXPORT_BASE_PATH=\\140.125.180.162\OpenInfo\03_每年檢核用\{yyyyMMdd}\loyc\v1\

# JSON 統計說明檔案路徑
JSON_BASE_PATH=../../../slnOpenInfo/Static/udata/json
ACADEMIC_YEAR=114
EVALUATION_CATEGORY=校務評鑑
```

## 使用方法

### 1. 匯出特定學校的報表

```bash
# 匯出國立政治大學的所有校務評鑑報表（限制10筆資料）
python evaluation_university.py university 0001 10

# 匯出國立臺灣科技大學的技專校院報表（限制5筆資料）
python evaluation_university.py university 0022 5
```

### 2. 匯出所有學校的報表

```bash
# 匯出所有學校的校務評鑑報表（每種報表限制100筆資料）
python evaluation_university.py all_universities 100
```

### 3. 匯出統合報表（不分學校）

```bash
# 匯出所有校務評鑑統合報表（每種報表限制50筆資料）
python evaluation_university.py all 50
```

## 輸出目錄結構

### 按學校匯出
```
\\140.125.180.162\OpenInfo\03_每年檢核用\20251128\loyc\v1\
├── 0001-國立政治大學\
│   ├── 大學校院校務評鑑第一週期(100年)認可結果.xlsx
│   ├── 大學校院校務評鑑第二週期(106至107年)認可結果.xlsx
│   └── 大學校院校務評鑑第三週期(112至114年)評鑑認可結果.xlsx
├── 0022-國立臺灣科技大學\
│   ├── 技專校院校務評鑑新週期-第一週期(108至112學年度)評鑑結果.xlsx
│   └── 技專校院校務評鑑新週期-第二週期(113至117學年度)評鑑結果.xlsx
└── ...
```

### 統合報表
```
\\140.125.180.162\OpenInfo\03_每年檢核用\20251128\loyc\v1\AllReports\
├── 大學校院校務評鑑第一週期(100年)認可結果.xlsx
├── 大學校院校務評鑑第二週期(106至107年)認可結果.xlsx
├── 大學校院校務評鑑第三週期(112至114年)評鑑認可結果.xlsx
├── 技專校院校務評鑑新週期-第一週期(108至112學年度)評鑑結果.xlsx
└── 技專校院校務評鑑新週期-第二週期(113至117學年度)評鑑結果.xlsx
```

## 技術架構

### 資料庫連接
- **HEIP_114_PRODUCTION**：校務評鑑實際資料
- **IP_114_PRODUCTION**：報表表頭定義和學校清單

### 學校類型識別
程式會自動檢查學校的 `UNIVERSITY_TYPE_NAME` 欄位：
- 包含「技專校院」：匯出技專相關報表
- 其他類型（一般大學、師範校院等）：匯出一般大學報表

### Excel 生成流程
1. 從 `SBR_REPORT_DISPLAY_FORM` 查詢動態表頭定義
2. 從對應的資料視圖查詢評鑑資料
3. 載入 JSON 統計說明檔案
4. 生成包含資料和統計說明的 Excel 檔案

## 錯誤處理

- 🔍 **資料庫連接錯誤**：自動重試並顯示詳細錯誤訊息
- 📊 **表頭定義缺失**：警告並使用預設欄位名稱
- 📁 **路徑無法存取**：自動建立目錄或提示權限問題
- 📄 **JSON 檔案缺失**：跳過統計說明但仍生成報表

## 注意事項

1. **網路路徑權限**：確保有 `\\140.125.180.162\OpenInfo` 的讀寫權限
2. **資料庫連線**：確保能連接到指定的 SQL Server
3. **檔案名稱**：中文檔名可能在某些系統上有相容性問題
4. **記憶體使用**：大量資料匯出時注意記憶體使用量

## 更新歷史

### v1.0.0 (2024-11-28)
- ✨ 新增按學校類型智能匯出功能
- ✨ 支援中文檔名和網路路徑匯出
- ✨ 整合動態表頭定義和統計說明
- 🐛 修復 Excel 生成時資料行被統計說明覆蓋的問題
- 🔧 優化檔案命名邏輯，移除學校ID前綴
├── db_service.py      # 資料庫連接服務
├── db_config.txt      # 資料庫配置檔案
└── README.md          # 本說明檔案
```

## 功能特色
- ✅ 支援 5 種校務評鑑報表類型
- ✅ 自動從 HEIP 資料庫查詢資料
- ✅ 生成包含統計說明的完整 Excel 報表
- ✅ 文字格式匯出，保留前置零等格式
- ✅ 支援單一報表或批量生成

## 支援報表類型
1. **InstitutionalEvaluationCycle1** - 大學校院校務評鑑第一週期(100年)認可結果
2. **InstitutionalEvaluationCycle2** - 大學校院校務評鑑第二週期(106至107年)認可結果
3. **InstitutionalEvaluationCycle3** - 大學校院校務評鑑第三週期(113至118學年度)評鑑結果
4. **InstitutionalEvaluationCycleTech1** - 技專校院校務評鑑第一週期(108至112學年度)評鑑結果
5. **InstitutionalEvaluationCycleTech2** - 技專校院校務評鑑第二週期(113至117學年度)評鑑結果

## 使用方法

### 1. 環境準備
```bash
# 安裝必要套件
pip install openpyxl pyodbc
```

### 2. 配置資料庫
確保 `db_config.txt` 包含正確的資料庫連接資訊：
```
server=資料庫伺服器
heip_database=HEIP_114_PRODUCTION
username=使用者名稱
password=密碼
```

### 3. 執行報表生成

#### 生成單一報表
```bash
python evaluation.py [報表ID]
```

範例：
```bash
python evaluation.py InstitutionalEvaluationCycle1
python evaluation.py InstitutionalEvaluationCycleTech2
```

#### 生成所有報表
```bash
python evaluation.py all
```

#### 限制查詢筆數
```bash
python evaluation.py [報表ID] [筆數]
python evaluation.py InstitutionalEvaluationCycle1 500
```

### 4. 輸出檔案
生成的 Excel 檔案會儲存在 `output/` 目錄中，檔名格式：
```
{報表ID}_evaluation_report.xlsx
```

## Excel 報表內容
每個 Excel 檔案包含兩個工作表：
1. **主要資料表** - 包含查詢到的評鑑資料
2. **統計說明** - 詳細的欄位定義和計算說明

## 特殊功能
- **文字格式匯出**：所有欄位均以文字格式儲存，保留 UNIVERSITY_ID 等欄位的前置零
- **燈號欄位**：自動識別燈號欄位並以彩色圓點顯示
- **統計說明**：自動載入對應的 JSON 定義檔案並生成說明頁面

## 注意事項
- 確保資料庫連接正常
- JSON 定義檔案路徑：`../../slnOpenInfo/Static/udata/json/114/校務評鑑/`
- 預設查詢筆數限制為 1000 筆
- 所有資料以文字格式儲存以保持原始格式

## 開發狀態
🚧 **開發中** - 此工具仍在持續開發和完善中

## 版本資訊
- 當前版本：開發版本
- 最後更新：2025/11/28
- 支援 Excel 格式：xlsx
- 支援資料庫：HEIP_114_PRODUCTION