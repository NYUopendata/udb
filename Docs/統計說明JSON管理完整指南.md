# 統計說明 JSON 檔案管理完整指南

## 📋 目錄

1. [概述](#概述)
2. [JSON 檔案結構](#json-檔案結構)
3. [從 C# 生成 JSON](#從-c-生成-json)
4. [報表資訊自動更新](#報表資訊自動更新)
5. [完整工作流程](#完整工作流程)
6. [工具程式說明](#工具程式說明)
7. [常見問題](#常見問題)

---

## 概述

本系統管理大專校院統計說明的 JSON 定義檔案，分為 113 年度（正式版）和 114 年度（測試版）。

### 檔案位置

```
slnOpenInfo/Static/udata/json/
├── 113/              # 113 學年度 (正式版)
│   ├── 財務類/
│   ├── 學生類/
│   ├── 教職類/
│   ├── 研究類/
│   └── 校務類/
└── 114/              # 114 學年度 (測試版)
    ├── 財務類/
    ├── 學生類/
    ├── 教職類/
    └── 研究類/
```

### 資料來源

- **C# 定義**：`IP_Web.Domain.{Finance|Student|Teacher}/ServiceLayer/StatDefinition/`
- **資料庫**：`IP_114_PRODUCTION.dbo.SBR_REPORT_DISPLAY`

---

## JSON 檔案結構

### 標準格式

```json
{
    "report_id": "StatRegularTeacher",
    "report_name": "教1-1.專任教師數-以「系(所)」統計",
    "version": "Current",
    "definitions": [
        {
            "seq": 0,
            "nodeType": 0,
            "title": "統計說明",
            "content": "",
            "children": []
        },
        {
            "seq": 1,
            "nodeType": 1,
            "title": "學年度：",
            "content": "學校之學年度，係於每年8月1日開始...",
            "children": []
        }
    ]
}
```

### 欄位說明

| 欄位 | 型別 | 說明 | 範例 |
|------|------|------|------|
| `report_id` | string | 報表 ID，對應資料庫 REPORT_ID | `"StatRegularTeacher"` |
| `report_name` | string | 完整報表名稱（含編號） | `"教1-1.專任教師數-以「系(所)」統計"` |
| `version` | string | 版本標示 | `"Current"` (113) / `"Test"` (114) |
| `definitions` | array | 統計說明定義陣列 | - |

### Definition 物件

| 欄位 | 型別 | 說明 | 可能值 |
|------|------|------|--------|
| `seq` | number | 順序編號 | `0, 1, 2...` |
| `nodeType` | number | 節點類型 | `0` (Root) / `1` (Sub) |
| `title` | string | 標題 | `"學年度："` |
| `content` | string | 內容說明 | 詳細文字描述 |
| `children` | array | 子項目 | 遞迴結構 |

---

## 從 C# 生成 JSON

### 步驟 1：識別變更的定義檔案

使用 Git 查詢特定作者的提交：

```powershell
# 查詢 hyh 從 11/25 14:12 之後的提交
git log --author="hyh" --since="2024-11-25 14:12" --name-only --pretty=format:"%h %s"
```

### 步驟 2：找出 DefinitionCollection.cs 檔案

```powershell
# 搜尋所有 DefinitionCollection.cs
git log --author="hyh" --since="2024-11-25 14:12" --name-only --pretty=format:"" | 
    Where-Object { $_ -like "*DefinitionCollection.cs" } | 
    Sort-Object -Unique
```

### 步驟 3：執行 Python 轉換腳本

```powershell
cd c:\code\udb
python add_version_wrapper.py
```

**腳本功能：**
- 讀取 C# `DefinitionCollection` 類別
- 轉換為 JSON 格式
- 自動對應欄位名稱（PascalCase → camelCase）
- 設定 version 為 "Test"（114 年度）

**欄位對應表：**

| C# 屬性 | JSON 欄位 | 說明 |
|---------|-----------|------|
| `Id` | `seq` | 序號 |
| `NodeType` (enum) | `nodeType` (number) | Root=0, Sub=1 |
| `Title` | `title` | 標題 |
| `Description` | `content` | 內容 |
| `SubDefinitions` | `children` | 子項目 |

### 步驟 4：檢查生成的 JSON

```powershell
# 確認檔案數量
Get-ChildItem "slnOpenInfo\Static\udata\json\114" -Recurse -Filter "*.json" | Measure-Object

# 檢查格式
Get-Content "slnOpenInfo\Static\udata\json\114\學生類\SirdCollegeGrandPeople.json" -Head 20
```

---

## 報表資訊自動更新

### 功能說明

從資料庫 `SBR_REPORT_DISPLAY` 查詢報表的 `REPORT_ID` 和 `REPORT_NAME`，自動更新到 JSON 檔案最上方。

### 執行方式

#### 更新 114 年度

```powershell
cd c:\code\udb\Docs\統計說明\報表清單程式
python 報表清單_快速執行.py
```

#### 更新 113 年度

```powershell
cd c:\code\udb\Docs\統計說明\報表清單程式
python 報表清單_113年度.py
```

#### 互動式更新（需要手動輸入連線資訊）

```powershell
python 報表清單_互動版.py
```

### 更新邏輯

```
查詢資料庫
    ↓
找到對應 JSON 檔案
    ↓
檢查是否已有 report_id/report_name
    ↓
┌─────────────┬─────────────┐
│ 資料相同    │ 資料不同    │
│ → 跳過      │ → 覆寫      │
└─────────────┴─────────────┘
    ↓
沒有欄位 → 新增到最上方
```

### 資料庫設定

連線資訊位於各腳本開頭：

```python
DB_CONFIG = {
    'server': '140.125.243.100',
    'database': 'IP_114_PRODUCTION',
    'driver': '{ODBC Driver 17 for SQL Server}',
    'username': 'loyc',
    'password': 'qwer%TGB'
}
```

### 報表群組對應

#### 114 年度（36 個報表）

| 群組 KEY | 類別 | 數量 |
|----------|------|------|
| `00001454CF77` | 學生類 | 4 |
| `00001454CF78` | 教職類 | 20 |
| `00001454CF7C` | 研究類 | 7 |
| `00001454CF7E` | 財務類 | 5 |

#### 113 年度（130 個報表）

涵蓋財務、學生、教職、研究、校務等所有類別。

---

## 完整工作流程

### 新增 114 年度報表定義

```mermaid
graph TD
    A[開發者修改 C# DefinitionCollection] --> B[提交 Git]
    B --> C[查詢 Git Log 找出變更檔案]
    C --> D[執行 add_version_wrapper.py]
    D --> E[生成 JSON 檔案到 114/ 目錄]
    E --> F[執行 報表清單_快速執行.py]
    F --> G[從資料庫更新 report_id/name]
    G --> H[檢查並提交變更]
```

### 命令序列

```powershell
# 1. 切換到功能分支
git checkout feat/114_report

# 2. 查詢變更的檔案（假設 hyh 在 11/25 之後修改）
git log --author="hyh" --since="2024-11-25 14:12" --name-only

# 3. 生成 JSON 檔案
python add_version_wrapper.py

# 4. 更新報表資訊
cd Docs\統計說明\報表清單程式
python 報表清單_快速執行.py

# 5. 檢查結果
git status
git diff slnOpenInfo/Static/udata/json/114/

# 6. 提交變更
git add slnOpenInfo/Static/udata/json/114/
git commit -m "feat: 新增 114 年度統計說明 JSON 定義"
```

### 維護 113 年度報表

```powershell
# 僅更新報表資訊（不重新生成 JSON）
cd Docs\統計說明\報表清單程式
python 報表清單_113年度.py
```

---

## 工具程式說明

### 核心工具

| 檔案 | 用途 | 使用時機 |
|------|------|----------|
| `add_version_wrapper.py` | 從 C# 轉換生成 JSON | 新增/修改統計說明定義 |
| `報表清單_快速執行.py` | 更新 114 年度報表資訊 | 114 JSON 生成後 |
| `報表清單_113年度.py` | 更新 113 年度報表資訊 | 資料庫報表名稱變更時 |

### 輔助工具

| 檔案 | 用途 | 使用時機 |
|------|------|----------|
| `報表清單_互動版.py` | 互動式連線設定 | 首次使用或連線測試 |
| `查詢報表群組.py` | 查詢報表群組資訊 | 了解資料庫結構 |

### 已廢棄（可刪除）

- ~~`報表清單.py`~~ - 被快速執行版取代
- ~~`config_template.py`~~ - 設定已內建在腳本中

---

## 常見問題

### Q1: 生成的 JSON 格式錯誤

**問題：** JSON 使用 PascalCase 或包含 `"Versions"` 包裝器

**解決：**
```powershell
# 重新執行轉換腳本，確保使用正確版本
python add_version_wrapper.py
```

確認輸出格式：
- ✅ 使用 `"version": "Test"`
- ✅ 小寫欄位：`seq`, `nodeType`, `title`, `content`, `children`
- ❌ 不使用：`"Versions": {"Current": [...]}`

### Q2: 資料庫連線失敗

**錯誤訊息：** `Login timeout expired` 或 `Could not open a connection`

**檢查清單：**
1. SQL Server 服務是否啟動
2. Server 名稱是否正確（`140.125.243.100`）
3. 帳號密碼是否正確
4. 防火牆設定

**測試連線：**
```powershell
python 報表清單_互動版.py
```

### Q3: UTF-8 BOM 問題

**錯誤訊息：** `Unexpected UTF-8 BOM`

**原因：** PowerShell `ConvertTo-Json` 產生的檔案包含 BOM

**解決：** 更新腳本已自動處理（使用 `utf-8-sig` 讀取，`utf-8` 寫入）

### Q4: 找不到 JSON 檔案

**可能原因：**
1. 報表只存在於其他年度（如只有 113 沒有 114）
2. 報表 ID 命名不一致
3. 報表已停用

**檢查方式：**
```powershell
# 列出所有 JSON 檔案
Get-ChildItem "slnOpenInfo\Static\udata\json\114" -Recurse -Filter "*.json" | 
    Select-Object BaseName

# 查詢資料庫中的報表
python 查詢報表群組.py
```

### Q5: 如何驗證 JSON 正確性

**檢查結構：**
```powershell
# 讀取前 20 行
Get-Content "slnOpenInfo\Static\udata\json\114\學生類\SirdCollegeGrandPeople.json" -Head 20

# 驗證 JSON 語法
python -c "import json; json.load(open('path/to/file.json', encoding='utf-8-sig'))"
```

**必要欄位檢查清單：**
- ✅ `report_id`（字串）
- ✅ `report_name`（字串）
- ✅ `version`（"Current" 或 "Test"）
- ✅ `definitions`（陣列）
- ✅ 每個 definition 包含：`seq`, `nodeType`, `title`, `content`, `children`

### Q6: version 應該設為什麼？

**規則：**
- **113 年度**：`"version": "Current"` - 正式發布版本
- **114 年度**：`"version": "Test"` - 測試階段版本

**切換時機：** 當 114 年度正式發布時，執行：
```python
# 批量更新 version
import json
from pathlib import Path

for json_file in Path('slnOpenInfo/Static/udata/json/114').rglob('*.json'):
    with open(json_file, 'r', encoding='utf-8-sig') as f:
        data = json.load(f)
    data['version'] = 'Current'
    with open(json_file, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=4)
```

---

## 附錄

### A. 相關文件

- `DefinitionCollection_JSON_Usage.md` - JSON 使用說明
- `DefinitionCollectionConversionGuide.md` - 轉換指南
- `JSON批次生成最佳實踐指南.md` - 批次生成建議

### B. 資料庫表結構

**SBR_REPORT_DISPLAY**

| 欄位 | 型別 | 說明 |
|------|------|------|
| REPORT_ID | varchar | 報表 ID |
| REPORT_NAME | varchar | 報表名稱 |
| REPORT_GROUP_KEY | varchar | 報表群組 KEY |
| REPORT_DESC | varchar | 報表描述 |
| ACTIVE | bit | 是否啟用 |

### C. 目錄結構

```
c:\code\udb\
├── add_version_wrapper.py              # JSON 轉換工具
├── slnOpenInfo/
│   └── Static/
│       └── udata/
│           └── json/
│               ├── 113/                # 113 年度 JSON
│               └── 114/                # 114 年度 JSON
├── IP_Web.Domain.Finance/              # 財務類 C# 定義
├── IP_Web.Domain.Student/              # 學生類 C# 定義
├── IP_Web.Domain.Teacher/              # 教職類 C# 定義
└── Docs/
    └── 統計說明/
        └── 報表清單程式/
            ├── 報表清單_快速執行.py    # 114 年度更新工具
            ├── 報表清單_113年度.py     # 113 年度更新工具
            ├── 報表清單_互動版.py      # 互動式工具
            └── 查詢報表群組.py         # 查詢工具
```

### D. 快速命令參考

```powershell
# 查看 Git 變更
git log --author="hyh" --since="2024-11-25 14:12" --oneline

# 生成 114 年度 JSON
python add_version_wrapper.py

# 更新報表資訊
cd Docs\統計說明\報表清單程式
python 報表清單_快速執行.py  # 114 年度
python 報表清單_113年度.py   # 113 年度

# 檢查 JSON 數量
Get-ChildItem "slnOpenInfo\Static\udata\json\114" -Recurse -Filter "*.json" | Measure-Object

# 驗證 JSON 格式
Get-Content "path\to\file.json" -Head 20
python -c "import json; print(json.load(open('path/to/file.json', encoding='utf-8-sig'))['version'])"

# 提交變更
git add slnOpenInfo/Static/udata/json/
git commit -m "feat: 更新統計說明 JSON 定義"
git push origin feat/114_report
```

---

## 維護者

- **建立日期**：2024-11-26
- **最後更新**：2024-11-26
- **維護者**：開發團隊

如有問題，請參考相關文件或聯繫開發團隊。
