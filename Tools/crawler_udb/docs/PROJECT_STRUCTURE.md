# UDB 爬蟲專案結構說明

## 格式驗證流程

`main.py` 的選項 1、3、4 在 CSV/Excel 匯出完成後，會呼叫 `check_export_format.py` 驗證 Excel 固定格式；CSV 不作為主流程阻擋條件。`core/ExportFormat.py` 提供匯出器與驗證器共用的欄位、總計、學校名稱與排序規則。輸出會放在 `yyyyMMddHHmm` 日期資料夾下，例如 `2026090416`。

匯出格式、排序或驗證流程有變更時，必須同步更新 `docs/EXPORT_FORMAT_SPEC.md`、`docs/ARCHITECTURE.md`、本文件與 `README.md`。

## 📁 目錄結構總覽

```
crawler_udb/                           # 專案根目錄
├── 📄 main.py                         # 🎯 程式進入點（互動式選單）
│
├── 📁 core/                           # 核心模組層
│   ├── 📄 __init__.py                 # 套件初始化
│   ├── 📄 UdbCrawler.py               # 爬蟲引擎核心（414 行）
│   ├── 📄 Validation.py               # 資料驗證引擎（CSV diff）
│   ├── 📄 ExcelExport.py              # Excel 匯出引擎（186 行）
│   ├── 📄 ExportFormat.py             # 固定欄位、排序與列轉換規則
│   ├── 📄 check_export_format.py      # Excel/CSV 格式檢查器
│   ├── 📄 Logger.py                   # 日誌系統（終端+檔案）
│   ├── 📄 FileReader.py               # .env 設定檔讀取器
│   └── 📄 Request.py                  # HTTP 請求封裝（延遲機制）
│
├── 📁 entities/                       # 實體層（資料模型）
│   ├── 📄 __init__.py                 # 套件初始化
│   ├── 📄 Result.py                   # 表冊結果實體
│   ├── 📄 ResultDetail.py             # 篩選條件明細
│   ├── 📄 TableData.py                # 表冊元資料
│   ├── 📄 SelectFilter.py             # 下拉選單篩選器
│   └── 📄 ValidateResult.py           # 驗證結果實體
│
├── 📁 parsers/                        # 解析器層（Strategy Pattern）
│   ├── 📄 __init__.py                 # 套件初始化
│   ├── 📄 FilterParser.py             # 抽象基底類
│   ├── 📄 LegacyFilterParser.py       # DOM 解析策略（目前使用）
│   └── 📄 APIFilterParser.py          # API 解析策略（預留）
│
├── 📁 docs/                           # 📚 文檔目錄
│   ├── 📄 ARCHITECTURE.md             # 完整架構文件（2,700+ 行）
│   ├── 📄 DEPLOYMENT.md               # 部署指南（500+ 行）
│   ├── 📄 FILTER_CONFIG_GUIDE.md      # 篩選器配置指南（250+ 行）
│   ├── 📄 CONFIG_EXAMPLES.md          # 配置範例（150+ 行）
│   ├── 📄 PROJECT_STRUCTURE.md        # 專案結構說明（本檔案）
│   └── 📄 QUICKSTART.md               # 快速開始指南（100+ 行）
│
├── 📁 crawler_result_csv/             # CSV 輸出目錄
│   └── 📄 YYYYMMDD_資訊公開各表冊數據異動檢測結果.csv
│
├── 📁 crawler_result_excel/           # Excel 輸出目錄
│   └── 📄 YYYYMMDD_類別_資訊公開各表冊數據異動檢測結果.xlsx
│
├── 📁 validation_result/              # 驗證報告目錄
│   └── 📄 YYYYMMDD_資訊公開各表冊數據異動檢測結果_驗證報告.xlsx
│
├── 📁 log/                            # 日誌目錄
│   └── 📄 YYYYMMDD_log.txt
│
├── 📁 __pycache__/                    # Python 快取（自動生成）
│
├── 📄 .env                            # ⚙️ 主配置檔（環境變數格式）
├── 📄 requirements.txt                # Python 依賴套件清單
└── 📄 README.md                       # 專案說明（含架構圖）
```

---

## 📋 核心檔案說明

### 1. main.py（程式進入點）
**行數：** ~50 行  
**職責：** 互動式選單，協調各模組執行
**位置：** `crawler_udb/main.py`（專案唯一根目錄 Python 檔案）

**主要功能：**
- 顯示操作選單（1. 檢測 / 2. 單表測試 / 3. 比對 / 9. 結束）
- 呼叫 core.UdbCrawler 執行爬取
- 呼叫 core.Validation 執行驗證
- 呼叫 core.ExcelExport 輸出報告

**使用範例：**
```python
from core.UdbCrawler import UdbCrawler
from core.Logger import Logger
from core.Validation import Validation
import core.ExcelExport as ExcelExport

logger = Logger()
crawler = UdbCrawler(logger)
results = crawler.run()
```

---

### 2. core/UdbCrawler.py（爬蟲引擎核心）
**行數：** 414 行  
**職責：** 網頁爬取、篩選條件解析、數據查詢
**位置：** `crawler_udb/core/UdbCrawler.py`

**類別結構：**
```python
class UdbCrawler:
    def __init__(self, logger: Logger)
    def fetch_table_data(self, category: str) -> list[TableData]
    def run(self) -> list[Result]
    def save_csv(self, result_list: list[Result])
```

**關鍵方法：**
- `fetch_table_data()`: 爬取單一類別的表冊列表（多執行緒）
- `run()`: 主執行流程，協調所有爬取任務
- `save_csv()`: 即時寫入 CSV 備份

**設計特色：**
- ThreadPoolExecutor 並行爬取 6 個類別
- 支援 3 種篩選模式（all / limited / year_only）
- 支援單表查詢模式（TABLE_MODE=single）
- 參數映射機制（HTML ID → API 參數）

---

### 3. core/Logger.py（日誌系統）
**行數：** ~80 行  
**職責：** 統一管理終端輸出與檔案日誌
**位置：** `crawler_udb/core/Logger.py`

**類別結構：**
```python
class Logger:
    def __init__(self)
    def print(self, content: str)
    def clear_screen(self)
```

**特色：**
- 雙輸出（終端 + 檔案）
- 時間戳記自動加入
- 跨平台清屏支援

---

### 4. core/FileReader.py（設定檔讀取器）
**行數：** ~100 行  
**職責：** 解析 .env 格式配置檔
**位置：** `crawler_udb/core/FileReader.py`

**主要方法：**
```python
def GetSetting(path: str = '.env') -> dict
def OpenWrite(path: str) -> TextIOWrapper
```

**解析特色：**
- 支援註解行（`#` 開頭）
- 型別自動推斷（bool / int / float / string）
- PARAM_ 前綴自動提取到 parametersDict
- OUTPUT_ 前綴識別輸出路徑

---

### 5. core/Request.py（HTTP 請求封裝）
**行數：** ~60 行  
**職責：** 統一管理 HTTP 請求，實作延遲機制
**位置：** `crawler_udb/core/Request.py`

**主要方法：**
```python
def get(url: str) -> Response
def post(url: str, data) -> Response
def delay() -> None
```

**特色：**
- 自動延遲（預設 0.5 秒）
- 自訂 HTTP 標頭
- 表單編碼支援

---

### 6. core/ExcelExport.py（Excel 匯出引擎）
**行數：** 186 行  
**職責：** 生成 CSV 與 Excel 報告
**位置：** `crawler_udb/core/ExcelExport.py`

**主要方法：**
```python
def exportCrawerResult(resultList: list[Result], fileName: str)
def exportValidateResult(validateResult: ValidateResult, fileName: str)
```

**輸出特色：**
- 按類別分檔（6 個類別各自獨立）
- 按表冊分工作表
- 自動合併儲存格（相同篩選條件）
- 格式化（標題粗體、千分位、邊框）
- 驗證報告彩色標註（綠/紅/黃）

---

### 7. core/Validation.py（資料驗證引擎）
**行數：** 207 行  
**職責：** 比對兩個時間點的數據差異
**位置：** `crawler_udb/core/Validation.py`

**類別結構：**
```python
class Validation:
    def __init__(self, logger: Logger, preName: str = None, newName: str = None)
    def validate(self, csv_folder: str = None) -> ValidateResult
    def _get_latest_csv_files(self) -> tuple[str, str]
    def _read_csv(self, file) -> dict
    def _compare_data(self, old_data: dict, new_data: dict) -> ValidateResult
```

**驗證類型：**
- 表冊缺失（新/舊）
- 篩選條件缺失（新/舊）
- 數據筆數不一致

---

## 📁 entities/ 實體層

### Result.py（表冊結果實體）
**行數：** ~100 行  
**位置：** `crawler_udb/entities/Result.py`

**類別：**
```python
class Result:
    tableName: str          # 表冊名稱（如：學1-1）
    shortCategory: str      # 短分類（如：學1）
    category: str           # 完整分類（如：學生類）
    details: list[ResultDetail]  # 明細清單
```

**方法：**
- `_get_category()`: 根據表冊名稱判斷類別
- `_get_short_category()`: 提取短分類編號

---

### ResultDetail.py（篩選條件明細）
**行數：** ~40 行

**類別：**
```python
class ResultDetail:
    tableName: str      # 表冊名稱
    filter: str         # 篩選條件名稱（如：學年度）
    value: str          # 篩選值（如：106）
    count: int          # 數據筆數
```

---

### TableData.py（表冊元資料）
**行數：** ~50 行

**類別：**
```python
class TableData:
    name: str           # 表冊名稱
    url: str            # 表冊詳情 URL
    filterUrl: str      # 篩選 API URL
    filters: list[SelectFilter]  # 篩選器清單
```

---

### SelectFilter.py（下拉選單篩選器）
**行數：** ~40 行

**類別：**
```python
class SelectFilter:
    select_name: str    # HTML 元素 ID（如：ddlYearList）
    label: str          # 標籤文字（如：學年度）
    values: list[str]   # 選項值清單
    cht_values: list[str]  # 選項中文清單
```

---

### ValidateResult.py（驗證結果實體）
**行數：** ~60 行

**類別：**
```python
class ValidateResult:
    errors: list[ValidateError]  # 錯誤清單
    additions: int      # 新增項目數
    deletions: int      # 刪除項目數
    changes: int        # 變更項目數
```

---

## 📁 parsers/ 解析器層

### FilterParser.py（抽象基底類）
**行數：** ~30 行

**抽象類別：**
```python
from abc import ABC, abstractmethod

class FilterParser(ABC):
    @abstractmethod
    def parse(self, html: str, url: str) -> list[SelectFilter]:
        pass
```

---

### LegacyFilterParser.py（DOM 解析策略）
**行數：** ~150 行

**職責：** 從 HTML DOM 提取篩選器

**實作邏輯：**
1. BeautifulSoup 解析 HTML
2. 選擇器：`.form-group select`
3. 提取：select[name/id], option[value], label text
4. 建構 SelectFilter 物件

---

### APIFilterParser.py（API 解析策略）
**行數：** ~80 行

**職責：** 從 JSON API 提取篩選器（預留）

**實作邏輯：**
1. 解析 JSON 回應
2. 提取 filters 陣列
3. 建構 SelectFilter 物件

---

## 📁 輸出目錄

### crawler_result_csv/
**內容：** CSV 格式爬取結果  
**檔名格式：** `YYYYMMDD_資訊公開各表冊數據異動檢測結果.csv`

**範例：**
```csv
表冊名稱,篩選條件,篩選值,資料筆數
學1-1,學年度,106,1234
學1-1,學年度,107,1256
```

---

### crawler_result_excel/
**內容：** Excel 格式爬取結果（按類別分檔）  
**檔名格式：** `YYYYMMDD_學生類_資訊公開各表冊數據異動檢測結果.xlsx`

**特色：**
- 多工作表（按表冊編號）
- 合併儲存格（相同篩選條件）
- 格式化樣式

---

### validation_result/
**內容：** 驗證比對報告  
**檔名格式：** `YYYYMMDD_資訊公開各表冊數據異動檢測結果_驗證報告.xlsx`

**特色：**
- 彩色標註：
  - 🟢 綠色：新增項目
  - 🔴 紅色：刪除項目
  - 🟡 黃色：數據變更

---

### log/
**內容：** 執行日誌  
**檔名格式：** `YYYYMMDD_log.txt`

**內容範例：**
```
[2026-02-09 14:30:15] 開始爬取表冊數據...
[2026-02-09 14:30:45] 完成爬取，共 118 張表冊
[2026-02-09 14:30:50] CSV 輸出完成
[2026-02-09 14:31:20] Excel 輸出完成
```

---

## 📄 配置檔案

### .env（主配置檔）
**格式：** 環境變數格式（KEY=VALUE）  
**行數：** ~120 行

**主要配置區塊：**
```env
# 基本設定
delayTime=0.5
rootUrl=http://...

# 篩選器模式
FILTER_MODE=year_only|limited|all
FILTER_NAMES=ddlYearList,ddluniversityList

# 表冊查詢模式
TABLE_MODE=all|single
SINGLE_TABLE=學1-1

# 輸出路徑
OUTPUT_CSV_PATH=.\\crawler_result_csv
OUTPUT_EXCEL_PATH=.\\crawler_result_excel

# 參數映射
PARAM_ddlYearList=Year
PARAM_ddlBuildTypeList=BuildType
```

---

### Setting.txt（舊版配置檔，已棄用）
**格式：** 冒號分隔（KEY:VALUE）  
**狀態：** 已由 .env 取代，保留以向後相容

---

### requirements.txt（依賴套件）
**內容：**
```text
requests>=2.28.0
beautifulsoup4>=4.11.0
xlsxwriter>=3.0.0
python-dotenv>=0.19.0
```

---

## 📚 文檔檔案

### README.md（專案說明）
**位置：** 專案根目錄  
**行數：** ~400 行  
**內容：**
- 系統架構圖（Mermaid）
- 快速開始指南
- 使用說明
- 配置範例
- 常見問題
- 版本歷史

---

### ARCHITECTURE.md（架構文件）
**行數：** 2,700+ 行  
**內容：**
- 系統概述
- 架構模式（分層架構）
- 核心模組詳解
- 資料流程
- 設計細節
- 網站改版重寫指南
- 實戰經驗與已知問題

---

### FILTER_CONFIG_GUIDE.md（篩選器配置指南）
**行數：** ~250 行  
**內容：**
- 篩選器模式詳解
- 配置範例
- 效能比較
- 故障排除
- 最佳實踐

---

### CONFIG_EXAMPLES.md（配置範例）
**行數：** ~150 行  
**內容：**
- 5 種常見使用場景
- 快速切換配置
- 組合建議

---

### DEPLOYMENT.md（部署指南）
**行數：** ~500 行  
**內容：**
- 部署前準備
- 標準部署流程
- 網路共享路徑部署
- 自動化排程設定
- 打包執行檔
- 維護與監控
- 故障排除
- 部署檢查清單

---

### PROJECT_STRUCTURE.md（本檔案）
**行數：** ~400 行  
**內容：**
- 目錄結構總覽
- 核心檔案說明
- 實體層詳解
- 解析器層詳解
- 輸出目錄說明
- 配置檔案說明
- 文檔檔案說明

---

## 🔗 檔案間依賴關係

```
main.py
  ├─→ UdbCrawler.py
  │     ├─→ Logger.py
  │     ├─→ FileReader.py
  │     ├─→ Request.py
  │     ├─→ entities/
  │     │     ├─→ Result.py
  │     │     ├─→ ResultDetail.py
  │     │     ├─→ TableData.py
  │     │     └─→ SelectFilter.py
  │     └─→ parsers/
  │           ├─→ FilterParser.py
  │           ├─→ LegacyFilterParser.py
  │           └─→ APIFilterParser.py
  │
  ├─→ Validation.py
  │     ├─→ Logger.py
  │     ├─→ FileReader.py
  │     └─→ entities/
  │           └─→ ValidateResult.py
  │
  └─→ ExcelExport.py
        ├─→ FileReader.py
        └─→ entities/
              ├─→ Result.py
              └─→ ValidateResult.py
```

---

## 📊 程式碼統計

| 檔案類別 | 檔案數量 | 總行數（估計） |
|---------|---------|--------------|
| 核心程式 | 7 | ~1,200 |
| 實體層 | 5 | ~280 |
| 解析器層 | 3 | ~260 |
| 文檔 | 6 | ~4,500 |
| 配置檔 | 2 | ~150 |
| **總計** | **23** | **~6,390** |

---

## 🎯 專案規模總結

- **核心功能模組：** 7 個
- **實體類別：** 5 個
- **解析策略：** 2 個（已實作 1 個）
- **輸出格式：** 3 種（CSV / Excel / Validation Excel）
- **配置模式：** 6 種組合（3 篩選 × 2 表冊模式）
- **支援類別：** 6 個（學生/教職/研究/校務/財務/評鑑）
- **可爬取表冊：** 118 張
- **並行執行緒：** 5 個
- **完整文檔頁數：** ~4,500 行

---

✅ **專案結構清晰，模組職責明確，文檔完整，可直接部署使用。**
