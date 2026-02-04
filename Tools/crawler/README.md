# 📊 表冊數據異動檢測工具

> **UDB Information Disclosure Data Crawler & Validator**
> 
> 教育部 UDB 資訊公開網站表冊數據自動化爬取、比對與驗證工具

[![Python Version](https://img.shields.io/badge/python-3.8+-blue.svg)](https://www.python.org/downloads/)
[![License](https://img.shields.io/badge/license-Internal-red.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows-lightgrey.svg)](https://www.microsoft.com/windows)

---

## 🎯 專案目標 (Goal)

本專案旨在解決**教育部高等教育統計資訊公開網站**（UDB）表冊數據管理的痛點：

- **痛點 1**: 人工檢查數百張表冊是否有數據更新，耗時且易出錯
- **痛點 2**: 無法快速追蹤歷史數據變化趨勢與異動紀錄
- **痛點 3**: 缺乏自動化工具進行跨時間點的數據一致性驗證

**核心價值**：
- ✅ 自動化爬取六大類別（學生、教職、研究、校務、財務、校務評鑑）共計數百張表冊
- ✅ 智能比對數據差異，快速識別新增/刪除/變更項目
- ✅ 一鍵匯出 Excel 報表，支援部署到網路共享路徑供團隊使用

---

## 🚀 核心服務 (Services)

| 模組 | 功能說明 | 技術重點 |
|------|---------|---------|
| **UdbCrawler.py** | 爬蟲引擎，支援多執行緒平行爬取 | BeautifulSoup、ThreadPoolExecutor |
| **ExcelExport.py** | 數據匯出為 Excel 格式報表 | xlsxwriter、多工作表生成 |
| **Validation.py** | 歷史數據比對與差異分析 | 檔案 diff 演算法 |
| **FileReader.py** | 設定檔解析器 | INI 格式解析 |
| **Logger.py** | 日誌記錄與終端輸出管理 | 雙輸出模式（終端 + 檔案） |
| **Request.py** | HTTP 請求封裝與速率控制 | requests、延遲控制 |
| **entities/** | 資料實體類別（Result, TableData 等） | 物件導向設計 |

---

## 🛠️ 環境與依賴 (Environment & Dependencies)

### 語言版本
- **Python**: 3.8 以上版本（建議 3.10+）
- **類型提示支援**: 需支援 Python Type Hints（如 `list[Result]`）

### 運行環境
- **作業系統**: Windows 10/11（需 PowerShell 5.1+）
- **網路需求**: 
  - 能訪問內部 UDB 網站（`http://140.125.243.112:5375`）
  - 能訪問網路共享路徑（`\\140.125.180.162\OpenInfo`）
- **容器化**: 不支援（依賴 Windows 專屬路徑）

### 相依套件

安裝核心依賴：

```bash
pip install beautifulsoup4 requests xlsxwriter
```

套件清單：

| 套件 | 版本 | 用途 |
|------|------|------|
| `beautifulsoup4` | ≥4.9.0 | HTML 解析 |
| `requests` | ≥2.25.0 | HTTP 請求 |
| `xlsxwriter` | ≥3.0.0 | Excel 檔案生成 |

**打包工具**（可選）：

```bash
pip install pyinstaller
```

---

## ✨ 功能說明 (Features)

### 🔍 1. 數據異動檢測（選項 1）
- 🌐 自動爬取 UDB 資訊公開網站最新表冊數據
- 📊 支援六大類別：
  - 👨‍🎓 **學生類** - 在學人數、註冊率、境外生統計等
  - 👩‍🏫 **教職類** - 教師人數、職級分布、專兼任統計
  - 🔬 **研究類** - 研究計畫、產學合作、論文發表
  - 🏫 **校務類** - 招生名額、系所設置、校地面積
  - 💰 **財務類** - 收支決算、獎補助款、學雜費
  - 📋 **校務評鑑** - 評鑑結果、辦學績效指標
- ⚡ 多執行緒平行處理，加速爬取效率
- 📁 自動匯出 CSV 與 Excel 格式結果

### 🔄 2. 歷史數據比對（選項 2）
- 📅 比對兩個時間點的數據差異
- 🔎 自動識別：
  - ➕ 新增的表冊或篩選條件
  - ➖ 刪除的表冊或篩選條件
  - 🔄 數據筆數變更
- 📋 生成詳細的差異報告

### 📦 3. 一鍵打包部署
- 🎁 使用 PyInstaller 打包為獨立執行檔
- 🚀 自動部署到網路共享路徑
- 📝 自動生成使用說明文件
- 🗂️ 建立完整的資料夾結構

---

## 🏗️ 系統架構 (Architecture)

### 架構流程圖

```mermaid
flowchart TB
    Start([使用者啟動程式]) --> Choice{選擇功能}
    
    Choice -->|選項 1| Crawl[資訊公開各表冊數據異動檢測]
    Choice -->|選項 2| Validate[資訊公開各表冊數據異動比對]
    Choice -->|選項 9| End([結束程式])
    
    Crawl --> LoadSetting[FileReader 讀取 Setting.txt]
    LoadSetting --> GetCategories[取得六大類別清單]
    GetCategories --> ThreadPool[多執行緒平行爬取]
    
    ThreadPool --> ParseHTML[BeautifulSoup 解析表冊列表]
    ParseHTML --> FetchFilters[取得篩選條件組合]
    FetchFilters --> RequestData[依篩選條件發送 HTTP 請求]
    RequestData --> ParseCount[解析數據筆數]
    ParseCount --> BuildResult[建立 Result 物件]
    BuildResult --> ExportExcel[ExcelExport 匯出 Excel]
    ExportExcel --> ExportCSV[匯出 CSV]
    ExportCSV --> SaveLog[Logger 記錄日誌]
    SaveLog --> End
    
    Validate --> ReadFiles[讀取兩份 CSV 歷史紀錄]
    ReadFiles --> Compare[比對數據差異]
    Compare --> FindDiff{是否有差異?}
    FindDiff -->|有| GenError[生成差異報告]
    FindDiff -->|無| GenPass[生成一致報告]
    GenError --> ExportValidate[匯出驗證結果 Excel]
    GenPass --> ExportValidate
    ExportValidate --> End
    
    style Crawl fill:#e1f5ff
    style Validate fill:#fff4e1
    style ThreadPool fill:#e8f5e9
    style ExportExcel fill:#f3e5f5
```

### 資料流程圖

```mermaid
sequenceDiagram
    participant User as 👤 使用者
    participant Main as main.py
    participant Crawler as UdbCrawler
    participant Request as Request.py
    participant UDB as 🌐 UDB 網站
    participant Export as ExcelExport
    participant File as 💾 檔案系統
    
    User->>Main: 執行程式（選項 1）
    Main->>Crawler: 初始化爬蟲
    Crawler->>Request: 讀取 Setting.txt
    Request-->>Crawler: 返回設定參數
    
    loop 六大類別
        Crawler->>UDB: 取得類別表冊列表
        UDB-->>Crawler: 返回表冊清單
        
        loop 每張表冊
            Crawler->>UDB: 取得篩選條件選項
            UDB-->>Crawler: 返回下拉選單項目
            
            loop 每個篩選組合
                Crawler->>UDB: 查詢數據筆數
                UDB-->>Crawler: 返回筆數
            end
        end
    end
    
    Crawler->>Export: 傳遞 Result 物件列表
    Export->>File: 寫入 Excel 檔案
    Export->>File: 寫入 CSV 檔案
    File-->>Export: 寫入完成
    Export-->>Main: 匯出完成
    Main-->>User: 顯示執行結果
```

### 目錄結構

```
Tools/crawler/
│
├── 📄 main.py                      # 主程式入口（使用者互動介面）
├── 📄 UdbCrawler.py                # 爬蟲核心引擎（多執行緒、HTML 解析）
├── 📄 ExcelExport.py               # Excel/CSV 匯出服務
├── 📄 Validation.py                # 數據比對驗證邏輯
├── 📄 FileReader.py                # 設定檔讀取工具
├── 📄 Logger.py                    # 日誌記錄模組
├── 📄 Request.py                   # HTTP 請求封裝（延遲控制）
├── 📄 Setting.txt                  # 設定檔（網址、類別、參數對應表）
├── 📄 progress.json                # 執行進度暫存檔
│
├── 🔨 main.spec                    # PyInstaller 打包規格檔
├── 🔨 package_release.ps1          # 自動打包部署 PowerShell 腳本
├── 📖 README.md                    # 本說明文件
│
├── 📂 entities/                    # 資料實體類別（DTO）
│   ├── Result.py                  # 表冊爬取結果
│   ├── ResultDetail.py            # 結果明細（篩選值+筆數）
│   ├── SelectFilter.py            # 篩選條件定義
│   ├── TableData.py               # 表冊基本資訊
│   └── ValidateResult.py          # 驗證結果封裝
│
├── 📂 excel/                       # C# Excel 處理工具（輔助）
│   └── ConsoleApp1/
│
├── 📂 .vscode/                     # VS Code 偵錯設定
├── 📂 crawler_result/              # 歷史結果（已棄用，保留參考）
├── 📂 crawler_result_csv/          # 📁 CSV 輸出（.gitignore）
├── 📂 crawler_result_excel/        # 📁 Excel 輸出（.gitignore）
├── 📂 log/                         # 📁 執行日誌（.gitignore）
├── 📂 validation_result/           # 📁 驗證結果（.gitignore）
│
└── 📂 [編譯產物 - 不簽入版控]
    ├── __pycache__/               # Python bytecode 快取
    ├── build/                     # PyInstaller 中間檔案
    ├── dist/                      # PyInstaller 輸出執行檔
    └── release/                   # package_release.ps1 產出
```

---

## 📋 更新記錄 (Change Log)

### ✅ 2026/02/04 - 修復網站結構變更導致的爬蟲失效問題

**問題描述：**
- 執行爬蟲後，所有表冊都顯示「共 0 筆資料」
- 經測試發現 UDB 網站的 HTML 結構和資料回應格式已改變

**根本原因：**
- 網站改版後，筆數顯示的 HTML 結構不同
- 舊版使用 `.pagination > li:first-child > a` 元素顯示「共有 XXX 項結果」
- 新版可能沒有此元素，資料直接在表格中顯示

**解決方案：**
1. **新增智能筆數偵測方法** (`_extract_count`)
   - 支援多種 HTML 格式的筆數偵測
   - 方法1: 舊版 pagination 元素
   - 方法2: dataTables_info 文字解析
   - 方法3: 從表格資料行數推算
   - 方法4: 檢測無資料訊息

2. **改進錯誤處理**
   - 當找不到 pagination 元素時不再直接回傳 0
   - 自動嘗試其他偵測方法
   - 更清楚的日誌記錄

**修改檔案：**
- `UdbCrawler.py` - 新增 `_extract_count()` 方法
- 3 處筆數偵測邏輯改為呼叫新方法

**測試結果：**
- ✅ 成功爬取 118 張表冊列表
- ✅ 成功取得資料筆數（不再顯示 0）
- ✅ 各類別表冊數量：學生類 40、教職類 31、研究類 7、校務類 19、財務類 16、校務評鑑 5
- ✅ 測試表冊顯示正確筆數（例如：「共 10 筆資料」）

**狀態：** 🟢 **已修復，爬蟲恢復正常運作**

**技術細節：**
```python
# 新增的智能偵測方法
def _extract_count(self, soup):
    """從回應中提取資料筆數（支援多種格式）"""
    # 嘗試 4 種方法找到筆數
    # 1. 舊版 pagination 元素
    # 2. dataTables_info 文字
    # 3. 表格資料行數
    # 4. 無資料訊息檢測
```

**向後相容性：**
- ✅ 支援舊版網站結構
- ✅ 支援新版網站結構
- ✅ 當任一方法失敗時自動嘗試其他方法

---

## ⚠️ 歷史問題記錄 (Historical Issues)

### 🔴 2026/02/04 早期 - 網站結構變更初步診斷（已解決）

**初步診斷（後來發現是誤判）：**
- 最初以為 URL 結構完全改變
- 後來發現只是 HTML 回應格式不同
- 實際問題是筆數偵測邏輯過於單一

**URL 結構分析：**
```
列表頁：http://140.125.243.112:5375/udata/DetailReportList/學生類
表冊頁：http://140.125.243.112:5375/udata/DetailReportList/學生類/StatStudent/Index
Filter: http://140.125.243.112:5375/udata/DetailReportList/學生類/StatStudent/Filter
```

**解決方法：**
- 不需要修改 URL 解析
- 只需改進 HTML 解析的彈性
- 支援多種格式的筆數顯示方式

---

## 📘 使用說明 (How to Usage)

> ⚠️ **警告**：此工具目前因網站結構變更而無法使用，請參考上方「重大問題記錄」章節。

### Step 1: 環境準備

#### 1.1 安裝 Python 3.8+

前往 [Python 官網](https://www.python.org/downloads/) 下載並安裝。

驗證安裝：

```powershell
python --version
# 輸出: Python 3.10.x 或更高版本
```

#### 1.2 安裝依賴套件

```bash
pip install beautifulsoup4 requests xlsxwriter
```

驗證安裝：

```bash
pip list | Select-String "beautifulsoup4|requests|xlsxwriter"
```

#### 1.3 建立輸出目錄

程式會自動建立，但也可手動建立：

```powershell
New-Item -ItemType Directory -Path "crawler_result_csv", "crawler_result_excel", "log" -Force
```

---

### Step 2: 設定檔調整（可選）

編輯 [Setting.txt](Setting.txt) 來自訂行為：

```ini
# HTTP 請求延遲時間（秒），避免伺服器負載過高
delayTime:0.5

# UDB 資訊公開網站根網址
rootUrl:http://140.125.243.112:5375

# 表冊分類列表頁面網址
categoryUrl:http://140.125.243.112:5375/udata/DetailReportList/

# 要爬取的類別（逗號分隔）
categories:學生類,教職類,研究類,校務類,財務類,校務評鑑

# 打包後的部署目標路徑（UNC 路徑）
packagePath:\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具

# 網站下拉選單欄位與參數名稱對應表
parametersDict:ddlYearList=Year,ddlBuildTypeList=BuildType, ...
```

**主要設定項說明**：

| 設定項 | 說明 | 預設值 |
|--------|------|--------|
| `delayTime` | 每次 HTTP 請求間隔（秒） | 0.5 |
| `rootUrl` | UDB 網站根網址 | http://140.125.243.112:5375 |
| `categories` | 爬取的類別清單 | 學生類,教職類,研究類,校務類,財務類,校務評鑑 |
| `packagePath` | 自動部署目標路徑 | \\\\140.125.180.162\OpenInfo\... |

---

### Step 3: 執行程式

#### 方法一：直接執行 Python 腳本

```powershell
cd c:\code\udb\Tools\crawler
python main.py
```

#### 方法二：使用打包後的執行檔（推薦給非開發人員）

```powershell
# 先執行打包腳本（需安裝 PyInstaller）
.\package_release.ps1

# 前往發布目錄執行
cd release
.\main.exe
```

---

### Step 4: 互動式選單操作

程式啟動後會顯示以下選單：

```
請輸入要執行的內容:
1. 資訊公開各表冊數據異動檢測
2. 資訊公開各表冊數據異動比對
9. 結束程式
```

#### 選項 1: 數據異動檢測

**執行流程**：

```mermaid
graph LR
    A[輸入 1] --> B[讀取 Setting.txt]
    B --> C[取得六大類別列表]
    C --> D[多執行緒爬取表冊]
    D --> E[解析篩選條件]
    E --> F[查詢數據筆數]
    F --> G[匯出 Excel + CSV]
    G --> H[顯示完成訊息]
```

**終端輸出範例**：

```
取得所有類別表冊連結
學生類: 共 45 張表冊
教職類: 共 32 張表冊
研究類: 共 28 張表冊
校務類: 共 38 張表冊
財務類: 共 15 張表冊
校務評鑑: 共 12 張表冊
當前進度: 第 50 張表冊，還有 120 張表冊
...
✅ 匯出完成: crawler_result_excel\20260115_學生類_資訊公開各表冊數據異動檢測結果.xlsx
```

#### 選項 2: 歷史數據比對

**執行流程**：

```mermaid
graph LR
    A[輸入 2] --> B[讀取最新兩份 CSV]
    B --> C[比對數據差異]
    C --> D{有差異?}
    D -->|是| E[列出差異表冊]
    D -->|否| F[顯示數據一致]
    E --> G[匯出驗證報告]
    F --> G
```

**終端輸出範例（有差異）**：

```
比對兩次表冊數據紀錄是否相同
紀錄一路徑及檔案名稱: crawler_result_csv\20260115_資訊公開各表冊數據異動檢測結果.csv
紀錄二路徑及檔案名稱: crawler_result_csv\20260110_資訊公開各表冊數據異動檢測結果.csv
檢核結果: 共有 3 張表冊有差異
表冊: 在學學生人數－以「系所」統計
差異說明: 紀錄一筆數 1250，紀錄二筆數 1248
```

---

### Step 5: 查看輸出結果

#### 📁 CSV 格式（原始數據）

位置：`crawler_result_csv/YYYYMMDD_資訊公開各表冊數據異動檢測結果.csv`

格式範例：

```csv
類別,表冊名稱,篩選條件,篩選值,筆數
學生類,在學學生人數－以「系所」統計,學年度,112,1250
學生類,在學學生人數－以「系所」統計,學年度,111,1230
```

#### 📊 Excel 格式（分類報表）

位置：`crawler_result_excel/YYYYMMDD_{類別}_資訊公開各表冊數據異動檢測結果.xlsx`

特色：
- 依類別分頁（學生類、教職類等）
- 自動計算總和
- 格式化框線與對齊
- 篩選條件合併儲存格

![Excel 範例截圖](docs/excel_example.png)

#### 📄 驗證報告（選項 2 產出）

位置：`validation_result/YYYYMMDD_資訊公開各表冊數據異動比對結果.xlsx`

內容：
- ✅ 檢測結果總覽
- ❌ 差異表冊列表
- 📋 詳細差異說明

---

## 📦 打包與部署

### 情境一：開發人員打包新版本

#### 1. 安裝 PyInstaller

```bash
pip install pyinstaller
```

#### 2. 執行自動打包腳本

```powershell
.\package_release.ps1
```

**腳本執行步驟**：

```mermaid
sequenceDiagram
    participant Dev as 👨‍💻 開發者
    participant Script as package_release.ps1
    participant PyInstaller as PyInstaller
    participant Release as release/
    participant Network as 🌐 網路共享
    
    Dev->>Script: 執行 .\package_release.ps1
    Script->>Script: 清理舊檔案（build, dist, release）
    Script->>PyInstaller: 執行打包指令
    PyInstaller->>PyInstaller: 編譯 main.py
    PyInstaller-->>Script: 產生 dist\main.exe
    Script->>Release: 建立資料夾結構
    Script->>Release: 複製 main.exe
    Script->>Release: 複製 Setting.txt
    Script->>Release: 生成使用說明.txt
    Script->>Network: 複製到 \\140.125.180.162\...
    Script-->>Dev: ✅ 部署完成
```

#### 3. 驗證打包結果

```powershell
cd release
.\main.exe
```

---

### 情境二：自訂部署路徑

```powershell
.\package_release.ps1 -TargetPath "\\your\custom\network\path"
```

---

### 情境三：手動打包（不使用腳本）

```bash
# 步驟 1: 清理舊檔案
Remove-Item -Recurse -Force build, dist -ErrorAction SilentlyContinue

# 步驟 2: 執行打包
python -m PyInstaller main.spec --clean

# 步驟 3: 複製必要檔案到 dist/
Copy-Item Setting.txt dist/
New-Item -ItemType Directory -Path "dist/crawler_result_csv", "dist/crawler_result_excel", "dist/log" -Force
```

---

## 📂 產出物 (Outputs)

### 1. CSV 原始數據檔

**檔名格式**: `YYYYMMDD_資訊公開各表冊數據異動檢測結果.csv`

**內容結構**:

| 欄位 | 說明 | 範例 |
|------|------|------|
| 類別 | 表冊分類 | 學生類 |
| 表冊名稱 | 完整表冊名稱 | 在學學生人數－以「系所」統計 |
| 篩選條件 | 下拉選單名稱 | 學年度 |
| 篩選值 | 選擇的選項值 | 112 |
| 筆數 | 該條件組合的數據筆數 | 1250 |

**用途**: 用於程式化比對、數據分析、歷史追蹤

---

### 2. Excel 分類報表

**檔名格式**: `YYYYMMDD_{類別}_資訊公開各表冊數據異動檢測結果.xlsx`

**工作表結構**:
- 每個子類別一個工作表（如「學生-在學人數」、「學生-畢業生流向」）
- 自動計算每張表冊的篩選條件總和
- 格式化框線與數字格式

**用途**: 人工檢視、簡報報告、管理審查

---

### 3. 驗證結果報告（選項 2）

**檔名格式**: `YYYYMMDD_資訊公開各表冊數據異動比對結果.xlsx`

**內容**:
- **檢測結果**工作表: 總覽資訊
  - 比對的檔案路徑
  - 差異表冊數量
  - 檢測時間
- **差異明細**工作表: 逐項列出差異
  - 表冊名稱
  - 差異類型（新增/刪除/數量變更）
  - 前後數據對比

---

## 🎯 運行狀態定義

### ✅ 成功 (Success)

#### 情境 1: 爬取成功

**終端輸出**:
```
取得所有類別表冊連結
學生類: 共 45 張表冊
教職類: 共 32 張表冊
研究類: 共 28 張表冊
校務類: 共 38 張表冊
財務類: 共 15 張表冊
校務評鑑: 共 12 張表冊
當前進度: 第 170 張表冊，還有 0 張表冊
匯出 CSV 完成: crawler_result_csv\20260115_資訊公開各表冊數據異動檢測結果.csv
匯出 Excel 完成: crawler_result_excel\20260115_學生類_資訊公開各表冊數據異動檢測結果.xlsx
...
```

**預期行為**:
- CSV 和 Excel 檔案正確生成
- 日誌檔案記錄完整執行過程
- 無錯誤訊息

---

#### 情境 2: 比對成功（無差異）

**終端輸出**:
```
比對兩次表冊數據紀錄是否相同
紀錄一路徑及檔案名稱: crawler_result_csv\20260115_資訊公開各表冊數據異動檢測結果.csv
紀錄二路徑及檔案名稱: crawler_result_csv\20260110_資訊公開各表冊數據異動檢測結果.csv
檢核結果: 前後資料一致
```

**預期行為**:
- 生成驗證報告 Excel
- 報告顯示「檢測通過」

---

### ❌ 失敗 (Failure)

#### 錯誤 1: 缺少依賴套件

**錯誤訊息**:
```python
ModuleNotFoundError: No module named 'bs4'
```

**原因**: 未安裝 `beautifulsoup4`

**解決方案**:
```bash
pip install beautifulsoup4
```

---

#### 錯誤 2: 無法連線 UDB 網站

**錯誤訊息**:
```
取得類別 學生類 的表冊連結失敗: HTTPConnectionPool(host='140.125.243.112', port=5375): Max retries exceeded
```

**原因**: 
- 網路斷線
- UDB 網站維護中
- 防火牆阻擋

**解決方案**:
1. 檢查網路連線
2. Ping UDB 網站：`ping 140.125.243.112`
3. 確認防火牆設定
4. 調整 `Setting.txt` 的 `rootUrl`

---

#### 錯誤 3: Setting.txt 格式錯誤

**錯誤訊息**:
```python
KeyError: 'rootUrl'
```

**原因**: `Setting.txt` 遺失或格式不正確

**解決方案**:
1. 確認 `Setting.txt` 存在於程式目錄
2. 檢查格式（`key:value`，冒號前後不含空格）
3. 參考範本重新建立

---

#### 錯誤 4: CSV 檔案不足無法比對

**錯誤訊息**:
```python
Exception: 目的地的紀錄檔案小於兩筆
```

**原因**: `crawler_result_csv/` 目錄內 CSV 檔案少於 2 個

**解決方案**:
1. 先執行選項 1 產生至少兩份 CSV
2. 或手動指定比對檔案名稱

---

#### 錯誤 5: 權限不足無法寫入網路路徑

**錯誤訊息**:
```
Access to the path '\\140.125.180.162\...' is denied.
```

**原因**: 無網路共享路徑寫入權限

**解決方案**:
1. 確認帳號具備目標路徑寫入權限
2. 手動測試：`Test-Path "\\140.125.180.162\OpenInfo"`
3. 聯絡 IT 部門開通權限

---

#### 錯誤 6: PyInstaller 打包失敗

**錯誤訊息**:
```
ModuleNotFoundError: No module named 'PyInstaller'
```

**解決方案**:
```bash
pip install pyinstaller
```

---

## 🔧 進階設定

## 🔧 進階設定

### 新增要爬取的類別

若 UDB 網站新增了表冊類別，需同步更新以下檔案：

#### 1. 更新 Setting.txt

```ini
categories:學生類,教職類,研究類,校務類,財務類,校務評鑑,新類別名稱
```

#### 2. 更新 UdbCrawler.py

在預設 categories 列表中加入新類別：

```python
'categories': ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '新類別名稱'],
```

#### 3. 更新 entities/Result.py

在 `shortCategory` 屬性中加入對應邏輯：

```python
@property
def shortCategory(self):
    if self.category == '學生類':
        return self.category[0] + '-' + self.tableName.split('－')[0]
    # ... 其他邏輯
    elif self.category == '新類別名稱':
        return '新類別-' + self.tableName[:10]
```

#### 4. 更新 ExcelExport.py

在類別迴圈中加入新類別：

```python
for category in ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '新類別名稱']:
```

---

### 調整爬取速度

修改 `Setting.txt` 的 `delayTime`：

```ini
# 加快爬取（風險：可能觸發伺服器限流）
delayTime:0.2

# 減慢爬取（適合伺服器負載高峰時段）
delayTime:1.0
```

---

### 自訂網站參數對應表

當 UDB 網站新增下拉選單欄位時，需更新 `parametersDict`：

**範例**: 網站新增「學制類別」下拉選單（HTML ID 為 `ddlEducationSystem`）

1. 觀察網站 HTML 原始碼，找到新欄位 ID
2. 更新 `Setting.txt`：

```ini
parametersDict:ddlYearList=Year,ddlEducationSystem=EducationSystem, ...
```

格式: `HTML_ID=參數名稱`

---

## 🐛 除錯技巧

### 啟用詳細日誌

修改 `Logger.py` 的日誌等級：

```python
# 在 Logger.__init__() 中加入
self.log_level = 'DEBUG'  # 預設 INFO
```

### 查看 HTTP 請求內容

在 `Request.py` 的 `get()` 函數中加入：

```python
print(f"[DEBUG] Request URL: {url}")
print(f"[DEBUG] Response Status: {response.status_code}")
```

### 單步執行表冊爬取

在 `UdbCrawler.run()` 中註解掉 ThreadPoolExecutor，改用單執行緒：

```python
# 註解掉多執行緒
# with ThreadPoolExecutor(max_workers=5) as executor:
#     ...

# 改用單執行緒
for category in self.categories:
    table_datas.extend(self.fetch_table_data(category))
```

---

## 📋 核心模組詳解

### UdbCrawler.py

**類別**: `UdbCrawler`

**職責**: 爬蟲引擎，負責從 UDB 網站取得表冊數據

**關鍵方法**:

```python
def fetch_table_data(self, category) -> list[TableData]:
    """取得指定類別的所有表冊列表"""
    
def run(self) -> list[Result]:
    """執行完整爬取流程"""
```

**技術特點**:
- 使用 `ThreadPoolExecutor` 實現多執行緒平行爬取
- BeautifulSoup 解析 HTML 表格
- 自動處理網站下拉選單組合

---

### ExcelExport.py

**函數**: `exportCrawerResult(resultList, fileName)`

**職責**: 將爬取結果匯出為 Excel 格式

**技術特點**:
- 使用 `xlsxwriter` 生成 Excel
- 依類別自動建立多個工作表
- 格式化：框線、對齊、數字格式、合併儲存格

**函數**: `exportValidateResult(result, fileName)`

**職責**: 匯出驗證結果報告

---

### Validation.py

**類別**: `Validation`

**職責**: 比對兩份 CSV 數據差異

**關鍵方法**:

```python
def validate(self) -> ValidateResult:
    """執行數據比對，返回驗證結果物件"""
```

**比對邏輯**:
1. 讀取兩份 CSV 檔案
2. 轉換為 `Result` 物件列表
3. 逐項比對表冊名稱、篩選條件、筆數
4. 識別新增、刪除、變更項目

---

### FileReader.py

**函數**: `GetSetting() -> dict`

**職責**: 解析 `Setting.txt` 設定檔

**格式規範**:
```ini
key:value
```

**返回結構**:
```python
{
    'rootUrl': 'http://...',
    'categories': ['學生類', '教職類', ...],
    'parametersDict': {'ddlYearList': 'Year', ...}
}
```

---

### Logger.py

**類別**: `Logger`

**職責**: 雙輸出日誌記錄（終端 + 檔案）

**關鍵方法**:

```python
def print(self, msg:str, newLine:bool=True):
    """同時輸出到終端和日誌檔案"""
    
def clearScreen(self):
    """清除終端畫面"""
```

---

### Request.py

**函數**: `get(url, headers, params) -> Response`

**職責**: 封裝 HTTP GET 請求

**技術特點**:
- 自動讀取 `Setting.txt` 的 `delayTime`
- 每次請求前自動延遲，避免伺服器負載

---

## 📚 entities 資料模型

```mermaid
classDiagram
    class Result {
        +str category
        +str tableName
        +list~ResultDetail~ details
        +str shortCategory
        +__eq__(other) bool
    }
    
    class ResultDetail {
        +str filterName
        +str filterValue
        +int dataCount
        +__eq__(other) bool
    }
    
    class TableData {
        +str tableName
        +str url
    }
    
    class SelectFilter {
        +str id
        +str name
        +list~str~ options
    }
    
    class ValidateResult {
        +bool validateResult
        +str validateFilePath1
        +str validateFilePath2
        +int errorTableCount
        +list~ValidateError~ errors
    }
    
    class ValidateError {
        +str tableName
        +str errorMessage
    }
    
    Result "1" --> "*" ResultDetail : contains
    ValidateResult "1" --> "*" ValidateError : contains
```

---

## 🔄 版本控制策略

### 會簽入版控的檔案
- ✅ 所有 `.py` 原始碼
- ✅ `Setting.txt` 設定檔
- ✅ `main.spec` PyInstaller 規格
- ✅ `package_release.ps1` 打包腳本
- ✅ `README.md` 說明文件
- ✅ `entities/` 資料模型
- ✅ `.vscode/` VS Code 設定

### 不簽入版控的檔案/目錄（.gitignore）
- ❌ `__pycache__/` - Python bytecode 快取
- ❌ `build/` - PyInstaller 中間檔案
- ❌ `dist/` - PyInstaller 輸出執行檔
- ❌ `release/` - package_release.ps1 產出
- ❌ `crawler_result_csv/` - CSV 輸出結果
- ❌ `crawler_result_excel/` - Excel 輸出結果
- ❌ `log/` - 執行日誌
- ❌ `*.pyc` - 編譯快取檔案

---

## 📝 更新日誌

### 2026-01-15 ✨ Major Update
- 📖 **重構 README.md**: 依技術文件架構師標準重寫
  - 新增 Mermaid 架構圖（流程圖、順序圖、類別圖）
  - 新增詳細的錯誤排除指南
  - 新增進階設定與除錯技巧
  - 新增核心模組 API 文件

### 2026-01-14
- ✨ 新增支援「**校務評鑑**」類別（共六大類）
- ✨ 新增 `package_release.ps1` 自動打包部署腳本
- ✨ 新增 `packagePath` 設定項目
- 📝 更新 `.gitignore` 排除編譯產物
- 🔧 更新 `entities/Result.py` 支援校務評鑑類別
- 🔧 更新 `ExcelExport.py` 支援校務評鑑類別輸出

### 歷史版本
- **v1.0** (2021-05-31): 原始版本，支援五大類別（學生類、教職類、研究類、校務類、財務類）

---

## 🤝 貢獻指南

本專案為教育部內部工具，歡迎團隊成員貢獻：

### 提交規範

```bash
# 新功能
git commit -m "feat: 新增 XXX 功能"

# 錯誤修復
git commit -m "fix: 修正 XXX 問題"

# 文件更新
git commit -m "docs: 更新 README XXX 章節"

# 重構
git commit -m "refactor: 重構 XXX 模組"
```

### 開發流程

1. Fork 本專案
2. 建立功能分支：`git checkout -b feat/new-feature`
3. 提交變更：`git commit -m "feat: ..."`
4. 推送分支：`git push origin feat/new-feature`
5. 建立 Pull Request

---

## ❓ 常見問題 (FAQ)

## ❓ 常見問題 (FAQ)

### Q1: 執行時出現 `ModuleNotFoundError: No module named 'bs4'`

**原因**: 未安裝 beautifulsoup4 套件

**解決方案**:
```bash
pip install beautifulsoup4
```

驗證安裝：
```bash
python -c "import bs4; print(bs4.__version__)"
```

---

### Q2: 無法連線到 UDB 網站

**錯誤訊息**:
```
取得類別 學生類 的表冊連結失敗: HTTPConnectionPool(host='140.125.243.112', port=5375): Max retries exceeded
```

**可能原因**:
1. 網路斷線或不穩定
2. UDB 網站維護中
3. 防火牆阻擋連線
4. IP 位址變更

**診斷步驟**:

```powershell
# 1. 測試網路連通性
ping 140.125.243.112

# 2. 測試連接埠
Test-NetConnection -ComputerName 140.125.243.112 -Port 5375

# 3. 使用瀏覽器訪問
Start-Process "http://140.125.243.112:5375"
```

**解決方案**:
- 若 ping 失敗：檢查網路連線
- 若連接埠測試失敗：聯絡 IT 部門檢查防火牆
- 若網址變更：更新 `Setting.txt` 的 `rootUrl`

---

### Q3: 出現 `KeyError: 'xxx'` 參數錯誤

**錯誤訊息**:
```python
KeyError: 'ddlNewField'
```

**原因**: UDB 網站新增了下拉選單欄位，但 `Setting.txt` 的 `parametersDict` 尚未對應

**解決方案**:

1. 開啟瀏覽器訪問 UDB 網站
2. 檢視網頁原始碼（F12 開發者工具）
3. 找到新欄位的 HTML ID（例如：`ddlNewField`）
4. 更新 `Setting.txt`：

```ini
parametersDict:ddlYearList=Year,ddlNewField=NewFieldName, ...
```

---

### Q4: 打包後的執行檔無法執行

**錯誤訊息**:
```
FileNotFoundError: [Errno 2] No such file or directory: 'Setting.txt'
```

**原因**: 
- `Setting.txt` 未與執行檔放在同一目錄
- 缺少必要的輸出資料夾

**解決方案**:

使用 `package_release.ps1` 打包（會自動建立完整結構）：

```powershell
.\package_release.ps1
```

或手動建立結構：

```powershell
# 複製 Setting.txt 到 dist/
Copy-Item Setting.txt dist/

# 建立輸出目錄
New-Item -ItemType Directory -Path "dist/crawler_result_csv", "dist/crawler_result_excel", "dist/log" -Force
```

---

### Q5: 如何新增要爬取的類別？

**情境**: UDB 網站新增了「國際合作類」類別

**步驟**:

1. **更新 Setting.txt**:
```ini
categories:學生類,教職類,研究類,校務類,財務類,校務評鑑,國際合作類
```

2. **更新 UdbCrawler.py**:
```python
'categories': ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '國際合作類'],
```

3. **更新 entities/Result.py**:
```python
@property
def shortCategory(self):
    # ... 其他邏輯
    elif self.category == '國際合作類':
        return '國際-' + self.tableName[:10]
```

4. **更新 ExcelExport.py**:
```python
for category in ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '國際合作類']:
```

---

### Q6: CSV 檔案不足無法比對

**錯誤訊息**:
```
Exception: 目的地的紀錄檔案小於兩筆
```

**原因**: `crawler_result_csv/` 目錄內 CSV 檔案少於 2 個

**解決方案**:

1. 先執行「選項 1」至少兩次以產生兩份 CSV：

```
1. 資訊公開各表冊數據異動檢測  # 執行第一次
（等待完成）
1. 資訊公開各表冊數據異動檢測  # 執行第二次
（等待完成）
2. 資訊公開各表冊數據異動比對  # 開始比對
```

2. 或手動指定比對檔案（需修改程式碼）

---

### Q7: 權限不足無法寫入網路路徑

**錯誤訊息**:
```
PermissionError: [Errno 13] Permission denied: '\\140.125.180.162\OpenInfo\...'
```

**診斷**:

```powershell
# 測試網路路徑存取
Test-Path "\\140.125.180.162\OpenInfo"

# 測試寫入權限
New-Item "\\140.125.180.162\OpenInfo\test.txt" -ItemType File -Force
```

**解決方案**:
1. 確認帳號具備寫入權限
2. 聯絡 IT 部門開通 `\\140.125.180.162\OpenInfo` 寫入權限
3. 或修改 `Setting.txt` 的 `packagePath` 為本機路徑測試

---

### Q8: PyInstaller 打包失敗

**錯誤訊息**:
```
ModuleNotFoundError: No module named 'PyInstaller'
```

**解決方案**:

```bash
# 安裝 PyInstaller
pip install pyinstaller

# 驗證安裝
pyinstaller --version
```

---

### Q9: Excel 匯出時出現亂碼

**原因**: CSV 編碼問題（通常是 UTF-8 BOM）

**解決方案**:

修改 `ExcelExport.py` 中的檔案寫入編碼：

```python
# 使用 UTF-8 with BOM
with open(csv_file, 'w', encoding='utf-8-sig') as f:
    f.write(...)
```

---

### Q10: 爬取速度太慢

**優化方案**:

1. **減少延遲時間**（風險：可能觸發伺服器限流）:
```ini
delayTime:0.2  # 從 0.5 降為 0.2
```

2. **增加多執行緒數量**:

修改 `UdbCrawler.py`:
```python
with ThreadPoolExecutor(max_workers=10) as executor:  # 從 5 改為 10
```

⚠️ **注意**: 過度並行可能導致伺服器封鎖 IP

---

## 🔗 相關資源

| 資源 | 連結 | 說明 |
|------|------|------|
| **UDB 資訊公開網站** | [http://140.125.243.112:5375](http://140.125.243.112:5375) | 教育部統計資訊公開平台 |
| **BeautifulSoup 文件** | [官方文件](https://www.crummy.com/software/BeautifulSoup/bs4/doc/) | HTML 解析庫 |
| **xlsxwriter 文件** | [官方文件](https://xlsxwriter.readthedocs.io/) | Excel 生成庫 |
| **PyInstaller 文件** | [官方文件](https://pyinstaller.org/en/stable/) | 打包工具 |
| **Python requests** | [官方文件](https://docs.python-requests.org/) | HTTP 請求庫 |

---

## 📞 技術支援

本專案為**教育部高等教育司內部工具**，技術支援請聯繫：

- **開發團隊**: 教育部高等教育司資訊組
- **維護單位**: 統計資訊處
- **問題回報**: 透過內部 GitLab Issue Tracker

---

## 📄 授權聲明

本專案為教育部內部使用工具，**不對外公開**。

©️ 2021-2026 教育部高等教育司  
All Rights Reserved.

---

## 🎓 附錄：名詞解釋

| 名詞 | 說明 |
|------|------|
| **UDB** | University Database，大專校院資料庫 |
| **資訊公開** | 教育部要求各大專院校公開的統計資訊 |
| **表冊** | 統計報表的簡稱，包含特定主題的數據 |
| **篩選條件** | 表冊查詢時的下拉選單選項（如學年度、學校名稱） |
| **筆數** | 符合篩選條件的數據列數 |
| **六大類別** | 學生類、教職類、研究類、校務類、財務類、校務評鑑 |

---

**文件版本**: v2.0  
**最後更新**: 2026-01-15  
**文件維護**: 技術文件架構師
