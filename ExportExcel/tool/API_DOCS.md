# Excel Generator API 文檔

## 目錄
- [概述](#概述)
- [安裝](#安裝)
- [快速開始](#快速開始)
- [API 參考](#api-參考)
- [範例](#範例)
- [常見問題](#常見問題)

## 概述

`excel_generator.py` 是一個用於從 JSON 統計定義生成 Excel 報表的 Python 工具，對應 C# 版本的 `GenerateExcel` 和 `GemboxeExportExcel`。

### 主要功能

- ✅ 從 JSON 檔案載入統計定義
- ✅ 生成 XLSX、CSV 格式報表
- ✅ 自動套用樣式（邊框、顏色、字型）
- ✅ 支援燈號欄位（彩色圓點）
- ✅ 自動數字格式化
- ✅ 統計說明區域生成

## 安裝

```bash
pip install openpyxl
```

或安裝所有相關套件：

```bash
pip install -r requirements.txt
```

## 快速開始

### 1. 基本使用

```python
from excel_generator import ExcelGenerator, DefinitionLoader

# 準備資料
headers = ["報表標題", "學年度", "學期", "人數"]
columns = ["YEAR", "SEMESTER", "COUNT"]
data = [
    {"YEAR": "113", "SEMESTER": "1", "COUNT": 12345},
    {"YEAR": "113", "SEMESTER": "2", "COUNT": 23456}
]

# 準備統計說明
definitions = [
    "統計說明",
    "一、學年度：係指【學年度】為篩選條件。",
    "二、學期：係指各學年度上、下學期。"
]

# 生成 Excel
generator = ExcelGenerator("報表名稱")
generator.generate_excel(data, headers, columns, definitions)
generator.save("output/report.xlsx")
```

### 2. 從 JSON 載入統計定義

```python
# 自動搜尋 JSON 路徑
json_path = DefinitionLoader.get_json_path(
    report_name="StatStudent",
    category="學生類",
    academic_year="113"
)

# 載入定義
definitions = DefinitionLoader.load_from_json(json_path)

# 生成報表
generator = ExcelGenerator("學生統計")
generator.generate_excel(data, headers, columns, definitions)
generator.save("output/report.xlsx")
```

### 3. 快速測試

```bash
# 使用範例資料測試
python quick_test.py

# 使用 JSON 定義測試
python quick_test.py --json
```

## API 參考

### DefinitionLoader

#### `load_from_json(json_path: str) -> List[str]`

從 JSON 檔案載入統計定義。

**參數:**
- `json_path` (str): JSON 檔案路徑

**返回:**
- `List[str]`: 統計說明字串列表

**異常:**
- `FileNotFoundError`: 檔案不存在
- `ValueError`: JSON 格式不正確

**範例:**

```python
definitions = DefinitionLoader.load_from_json(
    "slnOpenInfo/Static/udata/json/113/學生類/StatStudent.json"
)
```

#### `get_json_path(report_name: str, category: str, academic_year: str = "113") -> str`

自動搜尋 JSON 檔案路徑。

**參數:**
- `report_name` (str): 報表名稱 (例如: "StatStudent")
- `category` (str): 類別 ("學生類"/"教職類"/"校務類"/"財務類"/"研究類")
- `academic_year` (str, optional): 學年度 (預設: "113")

**返回:**
- `str`: JSON 檔案完整路徑

**範例:**

```python
json_path = DefinitionLoader.get_json_path(
    report_name="StatStudent",
    category="學生類",
    academic_year="113"
)
```

### ExcelGenerator

#### `__init__(form_name: str, config: Optional[ExcelConfig] = None)`

初始化 Excel 生成器。

**參數:**
- `form_name` (str): 報表名稱
- `config` (ExcelConfig, optional): 樣式配置

**範例:**

```python
# 使用預設配置
generator = ExcelGenerator("報表名稱")

# 使用自訂配置
config = ExcelConfig(title_bg_color="FFFF00")
generator = ExcelGenerator("報表名稱", config)
```

#### `generate_excel(...) -> Workbook`

生成 Excel 報表。

**參數:**
- `data` (List[Dict[str, Any]]): 資料列表
- `headers` (List[str]): 表頭列表（第一個元素是報表標題）
- `columns` (List[str]): 欄位名稱列表
- `definitions` (List[str]): 統計說明列表
- `file_type` (str, optional): 檔案類型 ("xlsx"/"csv")，預設 "xlsx"
- `money_unit` (str, optional): 金額單位，預設 ""

**返回:**
- `Workbook`: openpyxl Workbook 物件

**異常:**
- `ValueError`: 參數為空或格式錯誤

**範例:**

```python
wb = generator.generate_excel(
    data=my_data,
    headers=my_headers,
    columns=my_columns,
    definitions=my_definitions,
    file_type="xlsx",
    money_unit="單位：新臺幣千元"
)
```

#### `save(output_path: str, file_type: str = "xlsx")`

儲存 Excel 檔案。

**參數:**
- `output_path` (str): 輸出路徑
- `file_type` (str, optional): 檔案類型 ("xlsx"/"csv")，預設 "xlsx"

**範例:**

```python
generator.save("output/report.xlsx")
generator.save("output/report.csv", file_type="csv")
```

### ExcelConfig

Excel 樣式配置類別。

**屬性:**

```python
@dataclass
class ExcelConfig:
    title_bg_color: str = "C2E699"    # 標題列背景色 (RGB hex)
    odd_row_color: str = "FFFFFF"     # 奇數行背景色
    even_row_color: str = "FFFFCC"    # 偶數行背景色
    border_color: str = "000000"      # 邊框顏色
    freeze_panes: str = "A4"          # 凍結窗格位置
    col_small_width: int = 35         # 小欄寬
    col_large_width: int = 110        # 大欄寬
```

**範例:**

```python
config = ExcelConfig(
    title_bg_color="FFFF00",  # 黃色標題
    freeze_panes="A5"          # 凍結到第 5 行
)
generator = ExcelGenerator("報表", config)
```

## 範例

### 範例 1: 基本報表

```python
from excel_generator import ExcelGenerator

# 資料
data = [
    {"NAME": "張三", "SCORE": 85},
    {"NAME": "李四", "SCORE": 92}
]

headers = ["成績單", "姓名", "分數"]
columns = ["NAME", "SCORE"]
definitions = ["統計說明", "此為測試成績單"]

# 生成
generator = ExcelGenerator("成績單")
generator.generate_excel(data, headers, columns, definitions)
generator.save("grades.xlsx")
```

### 範例 2: 從 JSON 載入

```python
from excel_generator import ExcelGenerator, DefinitionLoader

# 載入 JSON 定義
definitions = DefinitionLoader.load_from_json(
    "slnOpenInfo/Static/udata/json/113/學生類/StatStudent.json"
)

# 查詢資料（這裡假設從資料庫查詢）
data = query_student_data()  # 您的資料查詢函數

# 生成報表
generator = ExcelGenerator("學生統計")
generator.generate_excel(
    data=data,
    headers=["學生統計報表", "學年度", "學期", "人數"],
    columns=["YEAR", "SEMESTER", "COUNT"],
    definitions=definitions
)
generator.save("student_report.xlsx")
```

### 範例 3: CSV 格式

```python
# 生成 CSV 格式
generator = ExcelGenerator("報表")
generator.generate_excel(
    data=data,
    headers=headers,
    columns=columns,
    definitions=definitions,
    file_type="csv"
)
generator.save("report.csv", file_type="csv")
```

### 範例 4: 自訂樣式

```python
from excel_generator import ExcelGenerator, ExcelConfig

# 自訂配置
config = ExcelConfig(
    title_bg_color="FFD700",  # 金色標題
    odd_row_color="F0F8FF",   # 淺藍色奇數行
    even_row_color="FFFFFF",  # 白色偶數行
    freeze_panes="A5"         # 凍結到第 5 行
)

# 使用自訂配置
generator = ExcelGenerator("自訂報表", config)
generator.generate_excel(data, headers, columns, definitions)
generator.save("custom_report.xlsx")
```

### 範例 5: 燈號欄位

```python
# 資料包含燈號欄位
data = [
    {
        "NAME": "項目A",
        "STATUS": "正常",
        "STATUS_LIGHT": "green"  # 欄位名稱包含 "LIGHT"
    },
    {
        "NAME": "項目B",
        "STATUS": "警告",
        "STATUS_LIGHT": "yellow"
    },
    {
        "NAME": "項目C",
        "STATUS": "異常",
        "STATUS_LIGHT": "red"
    }
]

headers = ["狀態報表", "項目", "狀態", "燈號"]
columns = ["NAME", "STATUS", "STATUS_LIGHT"]

generator = ExcelGenerator("狀態報表")
generator.generate_excel(data, headers, columns, definitions)
generator.save("status_report.xlsx")
```

## 常見問題

### Q1: 如何處理大量資料？

**A:** 對於超過 10,000 筆的資料，建議：
1. 分批處理
2. 使用 CSV 格式
3. 考慮使用 C# 版本（效能較好）

```python
# 分批處理範例
batch_size = 5000
for i in range(0, len(data), batch_size):
    batch_data = data[i:i+batch_size]
    generator = ExcelGenerator(f"報表_批次{i//batch_size + 1}")
    generator.generate_excel(batch_data, headers, columns, definitions)
    generator.save(f"output/report_batch_{i//batch_size + 1}.xlsx")
```

### Q2: JSON 格式支援哪些？

**A:** 支援兩種格式：

**Wrapper 格式:**
```json
{
  "version": "Current",
  "definitions": [
    {"nodeSeq": 0, "nodeType": 0, "nodeTitle": "標題", "nodeContent": "內容"}
  ]
}
```

**Array 格式:**
```json
[
  {"nodeSeq": 0, "nodeType": 0, "nodeTitle": "標題", "nodeContent": "內容"}
]
```

### Q3: 如何自訂欄寬？

**A:** 透過 ExcelConfig：

```python
config = ExcelConfig(
    col_small_width=50,   # 小欄寬 50
    col_large_width=150   # 大欄寬 150
)
```

### Q4: 支援哪些數字格式？

**A:** 自動識別以下格式：
- 整數: `#,##0`
- 小數: `#,##0.#####`
- 千元: `#,##0.000#####`
- 比率: `#,##0.00###`

### Q5: 如何處理中文編碼？

**A:** 
- JSON 檔案必須使用 UTF-8 編碼
- CSV 輸出使用 UTF-8 with BOM（Excel 可正確開啟）

```python
# CSV 會自動使用 UTF-8 with BOM
generator.save("report.csv", file_type="csv")
```

### Q6: 與 C# 版本的差異？

| 功能 | Python | C# (GemBox) |
|------|--------|-------------|
| 效能 | 中等 | 高 |
| 記憶體使用 | 較高 | 較低 |
| 適用資料量 | < 10,000 | > 10,000 |
| 授權 | 免費 (openpyxl) | 需授權 |
| 跨平台 | ✅ | ❌ (Windows) |

## 對應關係

| C# 類別/方法 | Python 類別/方法 |
|-------------|-----------------|
| `GenerateExcel<T>` | `ExcelGenerator` |
| `EntityToExcel()` | `generate_excel()` |
| `CreateRow()` | `generate_excel()` 內部實作 |
| `CreateDefinition()` | `_create_definitions()` |
| `DefinitionCollection.LoadFromJson()` | `DefinitionLoader.load_from_json()` |
| `GetJsonFilePath()` | `DefinitionLoader.get_json_path()` |

## 版本資訊

- **版本**: 1.0.0
- **建立日期**: 2025-11-25
- **相依套件**: openpyxl >= 3.1.0
- **Python 版本**: >= 3.7

## 授權

內部使用工具，遵循專案授權條款。
