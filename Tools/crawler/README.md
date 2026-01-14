# 表冊數據異動檢測工具

教育部 UDB 資訊公開網站表冊數據爬取與比對工具。

## 功能特色

- ✅ 自動爬取六大類別表冊資料
  - 學生類、教職類、研究類、校務類、財務類、校務評鑑
- ✅ 支援數據異動檢測
- ✅ 支援歷史數據比對
- ✅ 自動匯出 CSV 和 Excel 格式報表
- ✅ 可打包為獨立執行檔，自動部署到網路共享路徑

## 系統需求

- **Python**: 3.8 以上版本
- **作業系統**: Windows（PowerShell 支援）
- **網路**: 能存取 UDB 資訊公開網站及內部網路共享路徑

## 快速開始

### 1. 安裝依賴套件

```bash
pip install beautifulsoup4 requests xlsxwriter
```

### 2. 執行程式

```bash
python main.py
```

選擇功能：
- **選項 1**: 資訊公開各表冊數據異動檢測（爬取最新資料）
- **選項 2**: 資訊公開各表冊數據異動比對（比對歷史資料）
- **選項 9**: 結束程式

### 3. 查看結果

執行完成後，結果會自動儲存至：
- **CSV 格式**: `crawler_result_csv/YYYYMMDD_資訊公開各表冊數據異動檢測結果.csv`
- **Excel 格式**: `crawler_result_excel/YYYYMMDD_{類別}_資訊公開各表冊數據異動檢測結果.xlsx`

## 目錄結構

```
Tools/crawler/
│
├── main.py                      # 主程式入口
├── UdbCrawler.py                # 爬蟲核心邏輯
├── ExcelExport.py               # Excel 匯出功能
├── Validation.py                # 數據比對驗證
├── FileReader.py                # 檔案讀取工具
├── Logger.py                    # 日誌記錄模組
├── Request.py                   # HTTP 請求封裝
├── Setting.txt                  # 設定檔
├── progress.json                # 執行進度記錄
│
├── main.spec                    # PyInstaller 打包設定
├── package_release.ps1          # 打包部署腳本
├── README.md                    # 本說明文件
│
├── entities/                    # 資料實體類別
│   ├── Result.py               # 表冊結果
│   ├── ResultDetail.py         # 結果明細
│   ├── SelectFilter.py         # 篩選條件
│   ├── TableData.py            # 表冊資料
│   └── ValidateResult.py       # 驗證結果
│
├── excel/                       # Excel 處理工具（C#）
│   └── ConsoleApp1/
│
├── .vscode/                     # VS Code 設定
├── crawler_result/              # 歷史結果（保留）
├── crawler_result_csv/          # CSV 輸出（不簽入版控）
├── crawler_result_excel/        # Excel 輸出（不簽入版控）
├── log/                         # 執行日誌（不簽入版控）
├── validation_result/           # 驗證結果
│
└── [編譯產物]                   # 以下不簽入版控
    ├── __pycache__/
    ├── build/
    ├── dist/
    └── release/
```

## 設定檔說明

編輯 `Setting.txt` 來調整程式行為：

```ini
# 每次發送 Request 的時間間隔（秒）
delayTime:0.5

# 資訊公開網站網址
rootUrl:http://140.125.243.112:5375

# 抓取各表冊分類的網址
categoryUrl:http://140.125.243.112:5375/udata/DetailReportList/

# 預計要抓取哪些表冊分類（逗號分隔）
categories:學生類,教職類,研究類,校務類,財務類,校務評鑑

# 封裝輸出路徑（打包exe及相關檔案的目標路徑）
packagePath:\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具

# 網站下拉式選單參數對應表
parametersDict:ddlYearList=Year,ddlBuildTypeList=BuildType,...
```

### 主要設定項目

| 設定項 | 說明 | 預設值 |
|--------|------|--------|
| `delayTime` | 請求間隔時間（秒），避免伺服器負擔 | 0.5 |
| `rootUrl` | UDB 資訊公開網站根網址 | http://140.125.243.112:5375 |
| `categoryUrl` | 表冊分類列表頁面網址 | {rootUrl}/udata/DetailReportList/ |
| `categories` | 要爬取的類別清單 | 學生類,教職類,研究類,校務類,財務類,校務評鑑 |
| `packagePath` | 打包後的部署目標路徑 | \\\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具 |
| `parametersDict` | 網站篩選條件與參數對應關係 | （詳見設定檔） |

## 打包部署

### 安裝打包工具

```bash
pip install pyinstaller
```

### 方法一：手動打包

```bash
python -m PyInstaller main.spec --clean
```

執行檔會產生在 `dist/main.exe`

### 方法二：自動打包並部署（推薦）

```powershell
.\package_release.ps1
```

此腳本會自動：
1. ✅ 清理舊的編譯檔案
2. ✅ 使用 PyInstaller 打包程式
3. ✅ 建立發布資料夾結構
4. ✅ 複製執行檔及設定檔
5. ✅ 生成使用說明文件
6. ✅ 部署到網路共享路徑 `\\140.125.180.162\OpenInfo\03.驗證網站\表冊數據異動檢測工具`

### 自訂部署路徑

```powershell
.\package_release.ps1 -TargetPath "\\your\custom\path"
```

## 核心模組說明

### UdbCrawler.py
- 負責爬取 UDB 資訊公開網站表冊資料
- 支援多執行緒平行爬取，提升效率
- 自動解析表冊篩選條件並逐一測試數據筆數

### ExcelExport.py
- 匯出 Excel 格式報表
- 使用 xlsxwriter 產生格式化的 Excel 檔案
- 依類別分頁，自動計算筆數總和

### Validation.py
- 比對不同時間點的數據差異
- 識別新增、刪除、數量變更的表冊資料

### FileReader.py
- 讀取 Setting.txt 設定檔
- 解析設定參數並轉換為程式可用的格式

### Logger.py
- 記錄程式執行過程
- 同時輸出到終端機和日誌檔案

### Request.py
- 封裝 HTTP 請求
- 自動處理延遲時間，避免伺服器負擔

## 版本控制說明

### 會簽入版控的檔案
- ✅ 所有 `.py` 原始碼檔案
- ✅ `Setting.txt` 設定檔
- ✅ `main.spec` PyInstaller 設定
- ✅ `package_release.ps1` 打包腳本
- ✅ `README.md` 說明文件
- ✅ `entities/` 資料模型

### 不簽入版控的檔案/目錄（.gitignore）
- ❌ `__pycache__/` - Python 編譯快取
- ❌ `build/` - PyInstaller 編譯中間檔案
- ❌ `dist/` - PyInstaller 輸出的執行檔
- ❌ `release/` - 打包腳本產生的發布檔案
- ❌ `crawler_result_csv/` - CSV 輸出結果
- ❌ `crawler_result_excel/` - Excel 輸出結果
- ❌ `log/` - 執行日誌

## 更新日誌

### 2026-01-14
- ✨ 新增支援「**校務評鑑**」類別（共六大類）
- ✨ 新增 `package_release.ps1` 自動打包部署腳本
- ✨ 新增 `packagePath` 設定項目
- 📝 更新 `.gitignore` 排除編譯產物
- 📝 新增完整 `README.md` 文件
- 🔧 更新 `entities/Result.py` 支援校務評鑑類別
- 🔧 更新 `ExcelExport.py` 支援校務評鑑類別輸出

### 歷史版本
- 原始版本支援五大類別：學生類、教職類、研究類、校務類、財務類

## 常見問題

### Q: 執行時出現 `ModuleNotFoundError`
**A**: 請確認已安裝所有依賴套件：
```bash
pip install beautifulsoup4 requests xlsxwriter
```

### Q: 無法連線到 UDB 網站
**A**: 請檢查：
1. 網路連線是否正常
2. `Setting.txt` 中的 `rootUrl` 是否正確
3. 是否在內部網路環境

### Q: 出現 `KeyError: 'xxx'` 錯誤
**A**: 表示網站新增了下拉式選單選項，請更新 `Setting.txt` 中的 `parametersDict`，將新的選單欄位加入對應表。

### Q: 打包後的執行檔無法執行
**A**: 請確認：
1. `Setting.txt` 是否與執行檔放在同一目錄
2. 是否有建立 `crawler_result_csv` 和 `crawler_result_excel` 目錄
3. 使用 `package_release.ps1` 打包可確保目錄結構正確

### Q: 如何新增要爬取的類別？
**A**: 
1. 更新 `Setting.txt` 中的 `categories` 設定
2. 更新 `UdbCrawler.py` 中的預設 categories 列表
3. 更新 `entities/Result.py` 中的類別判斷邏輯
4. 更新 `ExcelExport.py` 中的類別迴圈

## 技術支援

本專案為教育部內部工具，相關問題請聯繫開發團隊。

---

**最後更新**: 2026-01-14  
**維護單位**: 教育部高等教育司
