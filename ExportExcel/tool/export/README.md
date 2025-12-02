# 報表匯出工具集

本工具集用於從資料庫查詢各類報表資料並匯出為 Excel 檔案。提供模組化設計，支援多種報表類型。

## 工具架構

### 核心共用模組
- **db_service.py**：資料庫連接和查詢服務
- **excel_generator.py**：Excel 檔案生成器
- **config.env**：統一配置檔案

### 報表類別

#### 📊 校務評鑑報表 (`校務評鑑/`)
支援一般大學和技專校院的校務評鑑報表匯出
- 按學校類型智能匯出
- 動態表頭對應
- 支援統合和分校匯出

#### 🔧 其他報表類型
（可擴展其他報表類別）

## 功能特色

- 🏗️ **模組化設計**：核心功能共用，報表類型分離
- 📊 **動態表頭對應**：從 `SBR_REPORT_DISPLAY_FORM` 資料表動態載入表頭定義
- 🗂️ **中文檔名**：使用中文報表名稱作為檔案名稱，清楚易讀
- 🌐 **網路路徑匯出**：支援匯出到指定的網路共享路徑
- 📅 **日期自動化**：路徑中的日期變數 `{yyyyMMdd}` 自動替換為當前日期
- 📈 **統計說明整合**：自動載入並加入統計說明到 Excel 檔案

## 檔案結構

```
db_service.py               # 資料庫連接和查詢服務（共用）
excel_generator.py          # Excel 檔案生成器（共用）
config.env                  # 統一配置檔案
test_excel.py              # 測試檔案
check_tech_reports.py      # 檢查工具

校務評鑑/                   # 校務評鑑報表專用
├── evaluation_university.py    # 按學校匯出校務評鑑報表
├── evaluation.py               # 統合校務評鑑報表匯出
└── README.md                   # 校務評鑑專用說明

[其他報表類別]/             # 未來可擴展的其他報表類型
```

## 配置設定

在 `config.env` 中設定共用配置：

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
```

## 使用各類報表工具

### 校務評鑑報表
請參考 `校務評鑑/README.md` 詳細說明

```bash
# 進入校務評鑑目錄
cd 校務評鑑

# 匯出特定學校的校務評鑑報表
python evaluation_university.py university 0001 10

# 匯出所有學校的校務評鑑報表
python evaluation_university.py all_universities 100
```

## 共用模組說明

### DatabaseConnection & DatabaseConfig
```python
from db_service import DatabaseConnection, DatabaseConfig

# 建立資料庫配置
config = DatabaseConfig(
    server='140.125.243.100',
    database='HEIP_114_PRODUCTION',
    username='loyc',
    password='qwer%TGB'
)

# 使用資料庫連接
with DatabaseConnection(config) as db:
    results = db.execute_query("SELECT * FROM table_name")
```

### ExcelGenerator
```python
from excel_generator import ExcelGenerator, DefinitionLoader

# 建立 Excel 生成器
generator = ExcelGenerator("報表名稱")

# 生成 Excel 檔案
wb = generator.generate_excel(
    data=data,
    headers=headers,
    columns=columns,
    definitions=definitions,
    file_type="xlsx",
    money_unit=""
)

# 儲存檔案
generator.save("output.xlsx")
```

## 新增其他報表類型

1. 在主目錄建立新的報表類別資料夾
2. 複製校務評鑑的程式架構
3. 修改報表定義和資料來源
4. 更新該類別的 README.md
5. 使用共用的 db_service 和 excel_generator

## 注意事項

1. **模組化設計**：各報表類型獨立在自己的資料夾中，使用共用的核心模組
2. **路徑引用**：子資料夾中的程式會自動引用父目錄的共用模組和配置檔案
3. **配置統一**：所有報表類型共用一個 `config.env` 配置檔案
4. **擴展性**：可以輕鬆新增其他報表類型而不影響現有功能

## 開發指南

### 新增報表類型步驟：
1. 建立新的報表類別資料夾（例如：`學生報表/`）
2. 複製校務評鑑的檔案架構作為範本
3. 修改報表定義、資料來源和查詢邏輯
4. 更新該類別的 README.md 說明
5. 在檔案開頭正確設定路徑以使用共用模組：
   ```python
   # 將父目錄加入路徑以使用共用模組
   sys.path.insert(0, os.path.dirname(os.path.dirname(__file__)))
   
   from db_service import DatabaseConnection, DatabaseConfig
   from excel_generator import ExcelGenerator
   ```

### 共用配置檔案引用：
```python
# 引用父目錄的 config.env
env_file = os.path.join(os.path.dirname(os.path.dirname(__file__)), "config.env")
```

這樣的架構確保了代碼的模組化、可維護性和擴展性。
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