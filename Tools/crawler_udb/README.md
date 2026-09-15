# UDB 資訊公開表冊數據異動檢測工具 v2026.2.9

[![Python Version](https://img.shields.io/badge/python-3.8%2B-blue)](https://www.python.org/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

基於 `ARCHITECTURE.md` 架構文件重寫的 UDB 資訊公開表冊數據異動檢測工具，支援靈活的篩選器配置、單表查詢、網路共享輸出與匯出格式自動驗證。

輸出流程固定為：檢測 → CSV/Excel 匯出 → Excel 格式驗證。CSV 會保留輸出但不作為主流程阻擋條件；選項 3 在 Excel 驗證通過後才會進行數據比對；選項 4 也會執行相同驗證。輸出資料夾格式為 `yyyyMMddHHmm`，例如 `2026090416`。

匯出格式、排序、驗證流程或檔案結構變更時，必須同步更新 `docs/EXPORT_FORMAT_SPEC.md`、`docs/ARCHITECTURE.md`、`docs/PROJECT_STRUCTURE.md` 與本 README。

## 📦 執行檔下載

已編譯的執行檔位於網路路徑：
```
\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具\UDB_Crawler.exe
```

**檔案清單：**
- `UDB_Crawler.exe` (17 MB) - 主執行檔
- `.env` - 環境設定檔（可修改網址、路徑等參數）
- `README.md` - 使用說明文件
- `BUILD_README.md` - 打包說明文件

**使用方式：**
1. 開啟網路路徑
2. 複製整個資料夾到本機（建議）
3. 修改 `.env` 設定檔（如需要）
4. 執行 `UDB_Crawler.exe`

## 🏗️ 系統架構

### 整體架構圖

```mermaid
graph TB
    User[👤 使用者] -->|互動式選單| Main[main.py]
    Main -->|選項1: 檢測| Crawler[core/UdbCrawler.py]
    Main -->|選項2: 單表測試| Crawler
    Main -->|選項3: 比對| Validation[core/Validation.py]
    
    Crawler -->|HTTP 請求| Request[core/Request.py]
    Crawler -->|日誌記錄| Logger[core/Logger.py]
    Crawler -->|讀取設定| FileReader[core/FileReader.py]
    Crawler -->|使用策略| Parser[parsers/]
    Crawler -->|輸出| Export[core/ExcelExport.py]
    
    Parser -->|DOM 解析| Legacy[LegacyFilterParser]
    Parser -->|API 解析| API[APIFilterParser<br/>預留]
    
    Crawler -->|生成| Entities[entities/<br/>Result/TableData/Filter]
    Validation -->|讀取| CSV[(CSV 檔案)]
    Export -->|輸出| CSV
    Export -->|輸出| Excel[(Excel 檔案)]
    Validation -->|輸出| Report[(驗證報告)]
    
    Request -->|爬取| UDB[🌐 UDB 網站]
    
    FileReader -->|解析| Config[.env 配置檔]
    
    style Main fill:#e1f5ff
    style Crawler fill:#fff4e6
    style Parser fill:#f3e5f5
    style UDB fill:#e8f5e9
    style Config fill:#fce4ec
```

### 資料流程圖

```mermaid
sequenceDiagram
    participant U as 使用者
    participant M as main.py
    participant C as UdbCrawler
    participant R as Request
    participant W as UDB 網站
    participant E as ExcelExport
    participant V as Validation
    
    U->>M: 執行程式
    M->>U: 顯示選單
    
    alt 選項 1: 數據檢測
        U->>M: 選擇 1
        M->>C: crawler.run()
        
        loop 6 個類別（並行）
            C->>R: GET 類別頁面
            R->>W: HTTP 請求
            W-->>R: HTML 回應
            R-->>C: 表冊列表
            
            loop 每張表冊
                C->>R: GET 表冊詳情
                R->>W: 取得篩選器
                W-->>R: HTML + 篩選器
                
                loop 篩選組合
                    C->>R: POST 查詢數據
                    R->>W: 帶參數請求
                    W-->>R: 數據筆數
                end
            end
        end
        
        C->>E: 輸出結果
        E->>E: 生成 CSV
        E->>E: 生成 Excel（6 類別）
        E-->>M: 完成
        M-->>U: 顯示結果
        
    else 選項 2: 數據比對
        U->>M: 選擇 2
        M->>V: validation.validate()
        V->>V: 讀取最近兩個 CSV
        V->>V: 比對差異
        V->>E: 生成驗證報告
        E->>E: Excel 彩色標註
        E-->>M: 完成
        M-->>U: 顯示差異報告
    end
```

### 分層架構

```
┌─────────────────────────────────────────────┐
│  使用者介面層 (CLI Interface)                │
│  - main.py（互動式選單）                     │
├─────────────────────────────────────────────┤
│  業務邏輯層 (Business Logic)                 │
│  - core/UdbCrawler.py（爬蟲引擎）            │
│  - core/Validation.py（驗證引擎）            │
│  - core/ExcelExport.py（報表生成）           │
├─────────────────────────────────────────────┤
│  解析器層 (Parser Strategy)                  │
│  - parsers/FilterParser.py（抽象介面）      │
│  - parsers/LegacyFilterParser.py（DOM 解析）│
│  - parsers/APIFilterParser.py（API 預留）   │
├─────────────────────────────────────────────┤
│  資料存取層 (Data Access)                    │
│  - core/Request.py（HTTP 封裝）              │
│  - core/FileReader.py（設定讀取）            │
│  - core/Logger.py（日誌管理）                │
├─────────────────────────────────────────────┤
│  實體層 (Entities)                           │
│  - entities/Result.py / ResultDetail.py     │
│  - entities/TableData.py / SelectFilter.py  │
│  - entities/ValidateResult.py               │
└─────────────────────────────────────────────┘
```

## 📊 輸出報表格式

### Excel 報表結構

生成的 Excel 檔案包含以下頁籤：

#### 1. 匯出清單（首頁）
顯示所有表冊的執行狀態總覽：

| 表冊名稱 | 類別 | 狀態 | 明細筆數 |
|---------|------|------|----------|
| 學1-1.正式學籍... | 學生類 | ✅ 成功 | 26 |
| 學2-1.學生人數... | 學生類 | ✅ 成功 | 32 |
| 評2-2.技專校院... | 校務評鑑 | ❌ 失敗 | 0 |

**特色：**
- 🟢 綠色標記：成功執行的表冊
- 🔴 紅色標記：執行失敗的表冊
- 📊 統計摘要：成功數量、失敗數量、總計
- 🔍 快速定位：一眼看出哪些表冊需要處理

#### 2. 類別數據頁籤
依類別分組顯示詳細數據：
- 學生類
- 教職類
- 研究類
- 校務類
- 財務類
- 校務評鑑

**特色：**
- 按表冊名稱排序
- 表頭僅寫一次（每頁籤頂部）
- 清晰的類別分組
- 合併儲存格格式化

### CSV 報表結構

包含以下欄位：
```
類別 | 表冊名稱 | 篩選條件(中文) | 篩選值 | 筆數
學生類 | 學1-1.正式學籍在學學生人數 | 學年度 | 110 | 315
學生類 | 學1-1.正式學籍在學學生人數 | 學年度 | 111 | 315
```

## ✨ 核心功能

### 🎯 主要特點
- **靈活篩選模式**: 支援全部篩選、指定篩選器、僅年度查詢三種模式
- **單表查詢**: 可透過關鍵字快速查詢特定表冊
- **網路共享輸出**: 支援輸出到網路共享路徑（UNC）
- **完整驗證**: CSV 差異比對，Excel 彩色標註報告
- **執行狀態追蹤**: Excel 首頁「匯出清單」顯示所有表冊成功/失敗狀態，含統計資訊
- **Strategy Pattern**: 篩選器解析策略，支援未來網站改版
- **並行處理**: ThreadPoolExecutor 加速資料抓取（6 類別並行）
- **詳細報表**: CSV + Excel 雙格式，支援分類、合併儲存格
- **模組化設計**: core/ 目錄統一管理核心模組，清晰的專案結構

### 📦 專案結構
```
crawler_udb/
├── main.py                    # 🎯 程式進入點（唯一根目錄 Python 檔案）
│
├── core/                      # 核心模組層
│   ├── __init__.py
│   ├── UdbCrawler.py          # 爬蟲引擎核心（414 行）
│   ├── Validation.py          # 資料驗證引擎（207 行）
│   ├── ExcelExport.py         # Excel 匯出引擎（186 行）
│   ├── Logger.py              # 日誌系統
│   ├── FileReader.py          # 設定檔讀取
│   └── Request.py             # HTTP 請求封裝
│
├── entities/                  # 實體層（資料模型）
│   ├── __init__.py
│   ├── Result.py              # 表冊結果實體
│   ├── ResultDetail.py        # 篩選條件明細
│   ├── TableData.py           # 表冊元資料
│   ├── SelectFilter.py        # 下拉選單篩選器
│   └── ValidateResult.py      # 驗證結果實體
│
├── parsers/                   # 解析器層（Strategy Pattern）
│   ├── __init__.py
│   ├── FilterParser.py        # 抽象基底類
│   ├── LegacyFilterParser.py  # DOM 解析策略（目前使用）
│   └── APIFilterParser.py     # API 解析策略（預留）
│
├── docs/                      # 📚 文檔目錄
│   ├── ARCHITECTURE.md        # 完整架構文件（2,700+ 行）
│   ├── DEPLOYMENT.md          # 部署指南（500+ 行）
│   ├── FILTER_CONFIG_GUIDE.md # 篩選器配置指南（250+ 行）
│   ├── CONFIG_EXAMPLES.md     # 配置範例（150+ 行）
│   ├── PROJECT_STRUCTURE.md   # 專案結構說明（560+ 行）
│   └── QUICKSTART.md          # 快速開始指南（100+ 行）
│
├── crawler_result_csv/        # CSV 輸出目錄
├── crawler_result_excel/      # Excel 輸出目錄
├── validation_result/         # 驗證報告目錄
├── log/                       # 日誌目錄
│
├── .env                       # ⚙️ 主配置檔
├── requirements.txt           # Python 依賴套件
└── README.md                  # 本檔案
```

## 🚀 快速開始

### 方式一：使用編譯好的執行檔（推薦）

**1. 從網路路徑取得執行檔**
```
網路位置: \\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具
```

**2. 複製到本機**
- 建議複製整個資料夾到本機使用
- 或直接從網路位置執行（需要網路連線）

**3. 修改設定檔（如需要）**
- 編輯 `.env` 檔案調整網址、篩選器、輸出路徑等參數
- 詳細設定說明請參考下方「配置設定檔」段落

**4. 執行程式**
- 雙擊 `UDB_Crawler.exe` 即可啟動

### 方式二：從原始碼執行（開發用）

**環境需求：**
- Python 3.8 或更高版本
- pip（Python 套件管理工具）
- 網路連線（存取 UDB 網站）
- （可選）網路共享路徑存取權限

**安裝步驟：**

**1. 安裝 Python 依賴套件**
```bash
pip install -r requirements.txt
```

**2. 配置設定檔**

編輯 `.env` 檔案：
```env
# 篩選器模式（all=全部組合 / limited=指定篩選器 / year_only=僅年度）
FILTER_MODE=year_only

# limited 模式使用：指定要使用的篩選器（逗號分隔）
FILTER_NAMES=ddlYearList,ddluniversityList

# 表冊查詢模式（all=所有表冊 / single=單表查詢）
TABLE_MODE=all

# single 模式使用：表冊關鍵字（如：學1-1）
SINGLE_TABLE=學1-1

# 輸出路徑（支援本機路徑或網路 UNC 路徑）
OUTPUT_CSV_PATH=.\\crawler_result_csv
OUTPUT_EXCEL_PATH=.\\crawler_result_excel
OUTPUT_VALIDATION_PATH=.\\validation_result
```

**3. 執行程式**
```bash
python main.py
```

## 📖 使用說明

### 主選單
```
請輸入要執行的內容:
1. 資訊公開各表冊數據異動檢測
2. 資訊公開各表冊數據異動比對
9. 結束程式
```

### 選項說明

#### 選項 1：資訊公開各表冊數據異動檢測
- 爬取 UDB 網站所有表冊數據
- 根據 `.env` 篩選器模式執行
- 輸出 CSV 和 Excel 報告
- 執行時間：
  - `FILTER_MODE=year_only`：約 27 秒（9 個年度）
  - `FILTER_MODE=all`：約 178 秒（162 個篩選組合）

#### 選項 2：資訊公開各表冊數據異動比對
- 自動選取最近兩次爬取結果
- 比對數據差異（新增/刪除/變更）
- 生成彩色標註 Excel 報告：
  - 🟢 綠色：新增項目
  - 🔴 紅色：刪除項目
  - 🟡 黃色：數據變更

## ⚙️ 進階配置

### 篩選器模式詳解

詳細說明請參閱 [FILTER_CONFIG_GUIDE.md](FILTER_CONFIG_GUIDE.md)

| 模式 | 說明 | 使用時機 | 執行時間 |
|------|------|---------|---------|
| `year_only` | 僅使用年度篩選器 | 日常監控 | ~27 秒 |
| `limited` | 指定特定篩選器組合 | 學校層級追蹤 | 視數量而定 |
| `all` | 所有篩選器組合 | 完整數據稽核 | ~178 秒 |

### 網路共享輸出配置

```env
# Windows UNC 路徑範例
OUTPUT_CSV_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
OUTPUT_EXCEL_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
OUTPUT_VALIDATION_PATH=\\\\140.125.180.162\\OpenInfo\\03.驗證網站
```

**注意事項：**
- 確保執行帳號有網路路徑寫入權限
- 路徑中的反斜線 `\` 需使用雙反斜線 `\\` 跳脫
- 建議先用本機路徑測試成功後再切換網路路徑

### 配置範例

詳細範例請參閱 [CONFIG_EXAMPLES.md](CONFIG_EXAMPLES.md)

**範例 1：日常監控（快速）**
```env
FILTER_MODE=year_only
TABLE_MODE=all
```

**範例 2：單表測試**
```env
FILTER_MODE=year_only
TABLE_MODE=single
SINGLE_TABLE=學1-1
```

**範例 3：學校層級完整追蹤**
```env
FILTER_MODE=limited
FILTER_NAMES=ddlYearList,ddluniversityList
TABLE_MODE=all
```

## 🐛 常見問題與解決

### 1. 編碼錯誤（Emoji 表情符號）

**問題：** CSV 檔案包含 emoji 導致 UnicodeEncodeError

**解決：**
- 已在 `UdbCrawler.py` 的 `save_csv()` 方法中實作 `errors='ignore'`
- 自動過濾無法編碼的字符

### 2. 參數映射錯誤

**問題：** 所有篩選條件查詢結果相同

**原因：** `.env` 中的 `PARAM_` 參數映射不正確

**解決：**
```env
# 正確映射
PARAM_ddlYearList=Year
PARAM_ddlBuildTypeList=BuildType
PARAM_ddlUniversityType=UniversityType
# ...
```

### 3. 驗證檔案排序錯誤

**問題：** `Validation.py` 選擇錯誤的檔案比對

**解決：** 已修正 `_get_latest_csv_files()` 排序邏輯
```python
# 修正後：取最舊和次新
sorted_files.sort()  # 由舊到新
return sorted_files[-2:]  # 取倒數兩個
```

### 4. 網路路徑無法寫入

**問題：** 輸出到網路共享路徑失敗

**檢查項目：**
1. 確認網路路徑可存取：`Test-Path \\server\share`
2. 確認有寫入權限
3. 檢查防火牆設定
4. 確認 `.env` 路徑格式正確（雙反斜線）

## 📊 輸出檔案說明

### CSV 輸出
- **檔名格式：** `YYYYMMDD_資訊公開各表冊數據異動檢測結果.csv`
- **欄位：** 表冊名稱, 篩選條件, 篩選值, 資料筆數
- **用途：** 歷史記錄、版本控制、程式化處理

### Excel 輸出
- **檔名格式：** `YYYYMMDD_類別_資訊公開各表冊數據異動檢測結果.xlsx`
- **特色：**
  - 按類別分檔（學生類、教職類等）
  - 按表冊分工作表
  - 自動合併儲存格（相同篩選條件）
  - 格式化（標題粗體、千分位、邊框）

### 驗證報告
- **檔名格式：** `YYYYMMDD_資訊公開各表冊數據異動檢測結果_驗證報告.xlsx`
- **特色：**
  - 彩色標註差異
  - 錯誤類型分類
  - 新增/刪除/變更明確標示

## 🔧 開發與除錯

### 啟用詳細日誌
日誌檔案位置：`./log/YYYYMMDD_log.txt`

### 手動測試篩選器

使用 Python REPL：
```python
import FileReader
from UdbCrawler import UdbCrawler
from Logger import Logger

logger = Logger()
crawler = UdbCrawler(logger)

# 查看設定
settings = FileReader.GetSetting()
print(f"篩選模式: {settings['filter_mode']}")
print(f"表冊模式: {settings['table_mode']}")
```

## 📚 延伸閱讀

- [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) - 完整架構文件（2,700+ 行）
- [docs/QUICKSTART.md](docs/QUICKSTART.md) - 5 分鐘快速開始
- [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md) - 完整部署指南
- [docs/FILTER_CONFIG_GUIDE.md](docs/FILTER_CONFIG_GUIDE.md) - 篩選器配置詳細指南
- [docs/CONFIG_EXAMPLES.md](docs/CONFIG_EXAMPLES.md) - 配置範例快速參考
- [docs/PROJECT_STRUCTURE.md](docs/PROJECT_STRUCTURE.md) - 專案結構說明

## 🚢 部署指南

### 打包為執行檔（PyInstaller）

```bash
# 安裝 PyInstaller
pip install pyinstaller

# 打包（單一檔案模式）
pyinstaller --onefile --name="UDB資訊公開檢測工具" main.py

# 打包（資料夾模式，啟動較快）
pyinstaller --onedir --name="UDB資訊公開檢測工具" main.py
```

### 部署到網路共享

**步驟：**
1. 複製整個 `crawler_udb` 資料夾到目標位置
2. 確保 `.env` 配置正確
3. 測試網路路徑權限：
   ```powershell
   Test-Path "\\140.125.180.162\OpenInfo\03.驗證網站"
   ```
4. 建立排程工作（Windows Task Scheduler）

### 自動化排程範例（PowerShell）

建立檔案 `schedule_crawler.ps1`：
```powershell
# 切換到工具目錄
cd "C:\Tools\crawler_udb"

# 執行爬蟲（選項 1，然後結束）
echo "1`n9" | python main.py

# 記錄執行結果
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
Write-Host "[$timestamp] 爬蟲執行完成" | Out-File -Append -FilePath ".\log\schedule.log"
```

**設定 Windows 排程工作：**
```powershell
# 建立每日凌晨 2:00 執行的排程
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" `
    -Argument "-File C:\Tools\crawler_udb\schedule_crawler.ps1"

$trigger = New-ScheduledTaskTrigger -Daily -At 2:00AM

Register-ScheduledTask -TaskName "UDB資訊公開檢測" `
    -Action $action -Trigger $trigger `
    -Description "每日自動執行 UDB 資訊公開表冊數據檢測"
```

## 📝 授權

本專案依照 MIT 授權條款發布。

## 👥 維護者

教育部高等教育司資訊管理團隊

## 🔄 版本歷史

### v2026.2.9（目前版本）
- ✅ 重構為 Strategy Pattern 架構
- ✅ 實作多篩選器模式（all/limited/year_only）
- ✅ 實作單表查詢模式
- ✅ 支援網路共享路徑輸出
- ✅ 修正編碼問題（emoji）
- ✅ 修正參數映射錯誤
- ✅ 修正驗證檔案排序錯誤
- ✅ 完整文檔（ARCHITECTURE.md, FILTER_CONFIG_GUIDE.md, CONFIG_EXAMPLES.md）

### v1.0（舊版）
- 基礎爬蟲功能
- Setting.txt 配置
- CSV 輸出

## 🆘 技術支援

遇到問題時：
1. 查看 `./log/` 目錄下的日誌檔案
2. 參閱 [ARCHITECTURE.md](ARCHITECTURE.md) 了解架構細節
3. 參閱 [FILTER_CONFIG_GUIDE.md](FILTER_CONFIG_GUIDE.md) 了解配置選項
4. 聯繫專案維護團隊
