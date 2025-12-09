# 第一階段檢核 - 各校匯出功能開發計畫

## 📋 目標
參考校務評鑑的 `evaluation_university.py`，開發第一階段檢核報表的各校分別匯出功能。

## 📂 參考檔案
- **校評範本**: `c:\code\udb\ExportExcel\tool\export\校務評鑑\evaluation_university.py`
- **現有程式**: `c:\code\udb\ExportExcel\tool\export\學生類\export_first_stage.py`

## 🎯 功能需求

### 1. 建立新檔案: `export_first_stage_by_university.py`
複製並改造 `export_first_stage.py`，參考 `evaluation_university.py` 的架構

### 2. 核心功能模組

#### 2.1 學校清單查詢
```python
def get_university_list():
    """
    從 OPENDATA_B_SBRD_UNIVERSITY_MTL 查詢學校清單
    
    Returns:
        - UNIVERSITY_ID (學校代碼)
        - UNIVERSITY_NAME (學校名稱)
        - UNIVERSITY_TYPE_NAME (學校類型: 一般大學/技專校院/專科學校)
        - UNIVERSITY_KEY (處理改名/重組學校)
    """
```

#### 2.2 單校報表生成
```python
def generate_university_first_stage_reports(university_id, limit=1000, base_output_dir=None):
    """
    生成單一學校的所有第一階段檢核報表
    
    Args:
        university_id: 學校代碼 (例如: "0001")
        limit: 查詢資料筆數限制
        base_output_dir: 輸出基礎目錄
        
    輸出結構:
        \\140.125.180.162\OpenInfo\03_每年檢核用\{yyyyMMdd}\loyc\{v1}\第一階段檢核\{UNIVERSITY_ID}-{UNIVERSITY_NAME}\
            ├── 學1-1.正式學籍在學學生人數-以「系(所)」統計.xlsx
            ├── 學2-1.畢業生數及其取得輔系、雙主修資格人數-以「系(所)」統計.xlsx
            ├── ...
            └── 教1-2.專任教師數-以「校」統計.xlsx
    """
```

#### 2.3 全校批次生成
```python
def generate_all_university_first_stage_reports(limit=1000, base_output_dir=None):
    """
    批次生成所有學校的第一階段檢核報表
    
    處理邏輯:
        1. 查詢學校清單 (get_university_list)
        2. 逐校處理 (generate_university_first_stage_reports)
        3. 顯示進度 ([1/147], [2/147], ...)
        4. 錯誤處理 (單校失敗不影響其他學校)
        5. 最終統計 (成功/失敗學校數)
    """
```

## 🔧 技術要點

### 1. 資料過濾
```python
# 查詢時需要加上學校篩選條件
query = f"""
SELECT * FROM {view_name} 
WHERE ACTIVE = '{data_active_status}'
  AND UNIVERSITY_KEY = ?  -- 優先使用 UNIVERSITY_KEY (處理改名學校)
  -- 或 UNIVERSITY_ID = ?
ORDER BY UNIVERSITY_ID
"""
```

### 2. 檔案命名規則
- **資料夾**: `{UNIVERSITY_ID}-{UNIVERSITY_NAME}`
  - 例如: `0001-國立臺灣大學`
- **檔案**: `{報表中文名稱}.xlsx`
  - 例如: `學1-1.正式學籍在學學生人數-以「系(所)」統計.xlsx`

### 3. 多執行緒優化
```python
# 參考現有的 5 執行緒架構
def export_university_reports_parallel(university_id, reports_list):
    """使用 5 執行緒並行處理單校報表"""
    with ThreadPoolExecutor(max_workers=5) as executor:
        futures = []
        for i, (report_id, report_name) in enumerate(reports_list):
            thread_id = (i % 5) + 1
            future = executor.submit(export_report_wrapper, 
                                     (report_id, report_name, output_path, thread_id, i+1, total))
            futures.append(future)
```

### 4. 錯誤處理
- 學校資料為空: 記錄警告但繼續處理其他報表
- 資料庫錯誤: 捕捉異常並記錄
- 檔案寫入失敗: 顯示錯誤但不中斷整體流程

### 5. 進度顯示
```python
print(f"🔄 [{i}/{total_universities}] 處理學校: {university_name} ({university_id})")
print(f"   [報表 {j}/{total_reports}] {report_name}")
print(f"   查詢到資料: {len(data)} 筆")
```

## 📝 實作步驟

### Phase 1: 基礎架構 (30分鐘)
- [ ] 複製 `export_first_stage.py` → `export_first_stage_by_university.py`
- [ ] 從 `evaluation_university.py` 複製 `get_university_list()` 函數
- [ ] 修改資料庫連接配置 (使用 HEIP_114_PRODUCTION)

### Phase 2: 單校匯出功能 (1小時)
- [ ] 實作 `generate_university_first_stage_reports()` 函數
- [ ] 修改 `export_report()` 函數，加入 `university_id` 和 `university_key` 參數
- [ ] 修改 SQL 查詢，加入學校過濾條件
- [ ] 建立學校專屬資料夾結構
- [ ] 測試單校匯出 (例如: `python export_first_stage_by_university.py university 0001`)

### Phase 3: 批次匯出功能 (30分鐘)
- [ ] 實作 `generate_all_university_first_stage_reports()` 函數
- [ ] 加入進度顯示和錯誤處理
- [ ] 統計成功/失敗學校數
- [ ] 測試批次匯出 (先用 3-5 所學校測試)

### Phase 4: 多執行緒優化 (1小時)
- [ ] 整合現有的 5 執行緒架構到各校匯出
- [ ] 確保執行緒安全 (資料庫連接、檔案寫入)
- [ ] 效能測試和調整

### Phase 5: 測試與優化 (30分鐘)
- [ ] 邊界測試 (無資料學校、改名學校)
- [ ] 效能測試 (全校批次匯出時間估算)
- [ ] 錯誤處理測試
- [ ] 文件撰寫 (使用說明)

## 🎨 命令列介面設計

```bash
# 顯示學校清單
python export_first_stage_by_university.py list

# 單校匯出 (所有 78 個報表)
python export_first_stage_by_university.py university 0001

# 全校批次匯出
python export_first_stage_by_university.py all

# 指定輸出路徑
python export_first_stage_by_university.py university 0001 --output "D:\output"

# 限制資料筆數 (測試用)
python export_first_stage_by_university.py university 0001 --limit 100
```

## 📊 預期效能

### 單校匯出時間估算
- **報表數量**: 78 個
- **5 執行緒並行**: ~15.6 個報表/執行緒
- **預估時間**: 1-2 分鐘/學校 (視資料量而定)

### 全校批次匯出時間估算
- **學校數量**: ~147 所
- **單校時間**: 1.5 分鐘 (平均)
- **總時間**: 147 × 1.5 = ~220 分鐘 (約 3.7 小時)
- **優化空間**: 可考慮學校層級的平行處理 (5 所學校同時執行)

## ⚠️ 注意事項

### 1. 資料庫連接
- 每個執行緒需要獨立的資料庫連接
- 查詢完畢後記得關閉連接
- 注意連接池限制

### 2. 檔案路徑處理
- Windows 路徑長度限制 (260 字元)
- 特殊字符處理 (學校名稱中的空白、括號等)
- 網路路徑存取權限

### 3. 記憶體管理
- 大量資料時分批處理
- 及時釋放不需要的變數
- 監控記憶體使用量

### 4. 改名/重組學校處理
- 優先使用 `UNIVERSITY_KEY` 查詢
- 處理歷史資料對應關係
- 參考 `evaluation_university.py` 的實作方式

## 🔍 測試案例

### 測試學校選擇
1. **一般大學**: 0001 (國立臺灣大學) - 資料量大
2. **技專校院**: 0015 (國立臺北科技大學) - 報表種類不同
3. **專科學校**: (選擇一所) - 特殊案例
4. **資料少的學校**: 測試邊界情況

### 測試項目
- [ ] 學校清單查詢正確
- [ ] 單校資料夾建立正確
- [ ] 78 個報表全部匯出
- [ ] 檔案命名正確
- [ ] 資料過濾正確 (只有該校資料)
- [ ] 統計說明載入正確
- [ ] 空資料處理正確
- [ ] 錯誤不影響其他報表
- [ ] 進度顯示正確
- [ ] 版本號自動遞增

## 📚 相關檔案清單

### 需要修改的檔案
1. `export_first_stage_by_university.py` (新建)
2. `config.env` (確認配置正確)

### 需要參考的檔案
1. `evaluation_university.py` (校評各校匯出範本)
2. `export_first_stage.py` (現有統一匯出程式)
3. `db_service.py` (資料庫服務)
4. `excel_generator.py` (Excel 生成器)

## 🎯 里程碑

- [ ] **Milestone 1**: 單校匯出功能完成 (預估 2 小時)
- [ ] **Milestone 2**: 批次匯出功能完成 (預估 30 分鐘)
- [ ] **Milestone 3**: 多執行緒優化完成 (預估 1 小時)
- [ ] **Milestone 4**: 測試與文件完成 (預估 30 分鐘)

**總預估時間**: 4 小時

## 💡 後續優化建議

1. **學校層級平行處理**: 同時處理 3-5 所學校 (需評估資料庫負載)
2. **增量匯出**: 只匯出有變更的報表
3. **斷點續傳**: 支援中斷後繼續執行
4. **Web 介面**: 提供圖形化選校匯出介面
5. **排程執行**: 自動化定時匯出

---

**建立日期**: 2025-12-09  
**建立者**: GitHub Copilot  
**狀態**: 待實作
