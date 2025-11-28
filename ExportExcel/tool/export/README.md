# 校務評鑑報表匯出工具

## 簡介
此工具用於從 HEIP 資料庫查詢校務評鑑資料並匯出為 Excel 報表格式，包含完整的統計說明頁面。

## 檔案結構
```
export/
├── evaluation.py       # 主程式：校務評鑑報表生成工具
├── excel_generator.py  # Excel 生成器（支援文字格式匯出）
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