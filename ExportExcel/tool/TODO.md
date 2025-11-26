# Excel 報表生成系統 - 待辦事項

## 當前進度摘要

### ✅ 已完成
1. **Python Excel Generator 建立**
   - `excel_generator.py` - 完整的 Excel 生成引擎（470行）
   - 支援 XLSX/CSV 格式
   - 自動樣式、燈號、數字格式化
   - 統計說明區域生成

2. **JSON 定義載入**
   - 支援雙格式：`nodeTitle/nodeContent` 和 `title/content`
   - 自動搜尋多個路徑
   - 測試成功：StatStudent.json（9條定義）

3. **資料庫整合模組**
   - `db_service.py` - SQL Server 連接層（232行）
   - DatabaseConnection - 連接管理
   - ReportDataService - 報表查詢方法
   - 配置檔案：`db_config.txt`（server=140.125.243.100, database=IP_114_PRODUCTION）

4. **報表清單管理系統**
   - `報表清單.py` - 報表配置管理程式
   - `報表清單.json` - 5個報表定義
   - 功能：init, list, get, add

5. **整合測試**
   - `test_integrated.py` - 資料庫表頭 + JSON 定義整合
   - 成功生成：`output/StatStudent_integrated_test.xlsx`
   - 包含：報表標題、11個表頭、1筆範例資料、9條統計說明

### 🔄 進行中
**從資料庫視圖查詢實際資料**
- 目標：將 `test_integrated.py` 的範例資料改為從資料庫查詢真實資料
- 相關檔案：
  * `報表清單.json` - 已定義報表與視圖對應
  * StatStudent → `OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW`
  * ViewModel：`StatStudentViewModel.cs`

### ⏳ 待處理

#### 1. 查詢資料庫視圖實際資料
**目標**：從 `OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW` 查詢資料填入報表

**步驟**：
1. 檢查視圖是否存在
   ```sql
   SELECT * FROM INFORMATION_SCHEMA.VIEWS 
   WHERE TABLE_NAME LIKE '%STAT_STUDENT%'
   ```

2. 如果視圖不存在，查詢資料表
   ```sql
   SELECT * FROM INFORMATION_SCHEMA.TABLES 
   WHERE TABLE_NAME LIKE '%STAT_STUDENT%'
   ```

3. 查詢視圖欄位結構
   ```sql
   SELECT COLUMN_NAME, DATA_TYPE 
   FROM INFORMATION_SCHEMA.COLUMNS 
   WHERE TABLE_NAME = 'OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW'
   ```

4. 對照 ViewModel 欄位（`StatStudentViewModel.cs`）
   - `ManualFlattenValue()` 定義了輸出順序：
     * YEAR, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
     * UNIVERSITY_ID, UNIVERSITY_NAME
     * ISCED_ID, ISCED_NAME
     * HEIP_SYSTEM_NAME
     * D_6_COUNT, D_7_COUNT, D_8_COUNT

5. 建立欄位對應關係
   - 資料庫欄位 → ViewModel 屬性 → Excel 表頭（中文）

#### 2. 更新 `db_service.py` 
**新增查詢方法**：
```python
def get_report_data(self, report_id: str, limit: int = None):
    """
    從報表清單取得視圖名稱，查詢報表資料
    
    Args:
        report_id: 報表 ID (如 StatStudent)
        limit: 限制筆數（可選）
    
    Returns:
        List[Dict]: 資料列表
    """
    # 1. 讀取 報表清單.json 取得 db_view
    # 2. 查詢視圖資料
    # 3. 回傳結果
```

#### 3. 更新 `test_integrated.py`
**改為查詢真實資料**：
```python
# 原本：
sample_data = [...]  # 手動建立範例資料

# 改為：
report_data = service.get_report_data(report_id, limit=10)
```

#### 4. 欄位對應機制
**建立對應表**：
- 方案 A：在 `報表清單.json` 加入 `field_mapping`
  ```json
  {
    "report_id": "StatStudent",
    "field_mapping": {
      "YEAR": "學年度",
      "BUILD_TYPE_NAME": "設立別",
      ...
    }
  }
  ```

- 方案 B：從 ViewModel.cs 的 `[Display(Name = "...")]` 自動解析

#### 5. 完整流程測試
1. 查詢資料庫視圖資料
2. 對應到 Excel 欄位
3. 生成完整 Excel
4. 驗證資料正確性

#### 6. 其他報表測試
測試其他 4 個報表：
- StatGraduateStudent
- StatUniversityStudent  
- StatTeacher
- StatLibary

---

## 相關檔案

### 核心檔案
- `excel_generator.py` - Excel 生成引擎
- `db_service.py` - 資料庫服務層
- `報表清單.py` - 報表配置管理
- `報表清單.json` - 報表定義資料

### 測試檔案
- `test_integrated.py` - 整合測試（當前使用範例資料）
- `test_statstudent.py` - StatStudent JSON 測試
- `test_db_connection.py` - 資料庫連接測試
- `quick_test.py` - 快速測試

### 配置檔案
- `db_config.txt` - 資料庫連接配置
- `requirements.txt` - Python 套件需求

### ViewModel 參考
- `IP_Web.Domain.Student/ServiceLayer/ViewModel/StatStudentViewModel.cs`
- 定義了 11 個輸出欄位及順序

---

## 資料庫資訊

**連接配置**：
- Server: 140.125.243.100
- Database: IP_114_PRODUCTION
- Username: loyc
- Password: （存於 db_config.txt）

**報表相關資料表**：
- `SBR_REPORT_DISPLAY` - 報表定義
- `SBR_REPORT_DISPLAY_FORM` - 報表表頭/欄位
- `OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW` - StatStudent 視圖（待確認）

---

## 下一步行動

### 立即執行
1. ✅ 建立此 TODO.md 文件
2. ⏳ 查詢資料庫確認視圖 `OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW` 是否存在
3. ⏳ 查詢視圖欄位結構
4. ⏳ 建立欄位對應關係

### 後續開發
5. 實作 `get_report_data()` 方法
6. 更新 `test_integrated.py` 使用真實資料
7. 測試完整流程
8. 測試其他報表

---

## 問題記錄

### 已解決
- ✅ JSON 欄位名稱不一致（nodeTitle vs title）→ 已支援雙格式
- ✅ 資料庫密碼錯誤 → 已建立互動式配置工具
- ✅ Excel 表頭未顯示 → 已修正為使用中文欄位名稱

### 待確認
- ⚠️ 視圖 `OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW` 是否存在？
- ⚠️ 視圖欄位名稱與 ViewModel 是否一致？
- ⚠️ 資料查詢需要過濾條件嗎（如學年度、學期）？

---

## 備註

**切換前狀態**：
- 報表清單系統已建立並測試成功
- 下一步是整合資料庫查詢真實資料
- 需要先確認視圖存在及欄位結構

**恢復工作時**：
1. 先執行：`python 查詢視圖.py` 確認視圖狀態
2. 檢查 ViewModel 欄位對應
3. 實作資料查詢功能
