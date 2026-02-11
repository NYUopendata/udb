# 多篩選器與單表查詢設定指南

## 📌 功能概述

新版 `.env` 配置支援兩大彈性功能：

1. **多篩選器模式** - 可以選擇查詢單一篩選器、多個篩選器或全部篩選器組合
2. **單表查詢模式** - 可以只查詢特定表冊，用於測試或特定表冊追蹤

---

## 🔧 篩選器模式設定 (FILTER_MODE)

### 1️⃣ year_only 模式（預設，最快）

**適用情境：** 只需要年度維度的資料，不需要其他維度

```env
FILTER_MODE=year_only
YEAR_FILTER_NAME=ddlYearList
```

**範例輸出：**
```
學1-1, 學年度, 106, 8942
學1-1, 學年度, 107, 9823
學1-1, 學年度, 108, 9846
...（每張表約 9 筆，總計約 1000 筆）
```

**執行時間：** ~30 秒（118 張表 × 9 年度）

---

### 2️⃣ limited 模式（推薦，平衡效能與完整性）

**適用情境：** 需要多個維度的資料，但不需要全部組合

```env
FILTER_MODE=limited
FILTER_NAMES=ddlYearList,ddluniversityList
```

**範例輸出：**
```
學1-1, 學年度, 106, 8942
學1-1, 學年度, 107, 9823
學1-1, 學校名稱, 國立臺灣大學, 1250
學1-1, 學校名稱, 國立政治大學, 980
學1-1, 學校名稱, 國立清華大學, 1100
...（每張表約 9 年度 + 147 學校 = 156 筆）
```

**執行時間：** ~5 分鐘（118 張表 × 156 筆）

**常用組合：**
```env
# 年度 + 學校（最常用）
FILTER_NAMES=ddlYearList,ddluniversityList

# 年度 + 設立別 + 學校類別
FILTER_NAMES=ddlYearList,ddlBuildTypeList,ddlUniversityType

# 年度 + 學校 + 學期
FILTER_NAMES=ddlYearList,ddluniversityList,ddlSemesterList
```

---

### 3️⃣ all 模式（最完整，但非常慢）

**適用情境：** 需要所有篩選器的笛卡爾積組合

```env
FILTER_MODE=all
```

**範例輸出：**
```
學1-1, 學年度=106&學校=臺大&設立別=國立&學期=1, ..., 450
學1-1, 學年度=106&學校=臺大&設立別=國立&學期=2, ..., 430
學1-1, 學年度=106&學校=政大&設立別=國立&學期=1, ..., 380
...（每張表可能數千筆）
```

**執行時間：** ~數小時（取決於篩選器數量）

⚠️ **警告：** 此模式會產生大量請求，不建議在生產環境使用

---

## 📊 表冊查詢模式設定 (TABLE_MODE)

### 🔹 all 模式（預設）

查詢所有 118 張表冊

```env
TABLE_MODE=all
```

---

### 🔹 single 模式（單表查詢）

只查詢包含指定關鍵字的表冊

```env
TABLE_MODE=single
SINGLE_TABLE=學1-1
```

**匹配邏輯：** 不區分大小寫，部分匹配

**範例：**

| SINGLE_TABLE | 會匹配到的表冊 |
|--------------|----------------|
| `學1-1` | 學1-1.日間學士班學生註冊人數統計-以「系(所)」統計 |
| `教1` | 教1.專任教師人數-以「校」統計 |
| `財務` | 所有包含「財務」的表冊 |
| `以「校」統計` | 所有以校為統計單位的表冊 |

**適用情境：**
- ✅ 測試特定表冊的爬蟲邏輯
- ✅ 只追蹤特定表冊的資料變化
- ✅ 快速驗證篩選器配置

---

## 💡 實用配置範例

### 範例 1：快速測試（最快）

```env
# 只查詢單一表冊的年度資料
FILTER_MODE=year_only
YEAR_FILTER_NAME=ddlYearList

TABLE_MODE=single
SINGLE_TABLE=學1-1
```

**輸出：** 9 筆資料（9 個年度）  
**執行時間：** < 5 秒

---

### 範例 2：學校層級資料追蹤（推薦）

```env
# 查詢年度 + 學校兩個維度
FILTER_MODE=limited
FILTER_NAMES=ddlYearList,ddluniversityList

TABLE_MODE=all
```

**輸出：** ~18,000 筆資料（118 表 × 156 筆）  
**執行時間：** ~5 分鐘

---

### 範例 3：特定表冊的完整資料

```env
# 單一表冊，查詢所有篩選器組合
FILTER_MODE=all

TABLE_MODE=single
SINGLE_TABLE=學1-1
```

**輸出：** 數百到數千筆（取決於該表有幾個篩選器）  
**執行時間：** ~1 分鐘

---

### 範例 4：生產環境監控（預設）

```env
# 所有表冊，只查年度維度
FILTER_MODE=year_only
YEAR_FILTER_NAME=ddlYearList

TABLE_MODE=all
```

**輸出：** ~1,000 筆資料（118 表 × 9 年度）  
**執行時間：** ~30 秒

---

## 🔍 可用篩選器名稱參考

| 篩選器 ID | 中文名稱 | API 參數 | 典型選項數 |
|-----------|----------|----------|------------|
| `ddlYearList` | 學年度 | Year | 9 |
| `ddluniversityList` | 學校名稱 | UniversityList | 147 |
| `ddlBuildTypeList` | 設立別 | BuildType | 2 |
| `ddlUniversityType` | 學校類別 | UniversityType | 3 |
| `ddlSemesterList` | 學期 | Semester | 2 |
| `ddlEduSystem` | 學制班別 | EduSystem | 3-8 |
| `ddlCountyList` | 縣市別 | County | 22 |

**查看完整列表：** 參考 `.env` 中的 `PARAM_*` 設定

---

## ⚙️ 執行方式

### 方式 1：使用 main.py 互動介面

```bash
python main.py
# 選擇 1 (開始爬取資訊公開表冊)
# 選擇 2 (匯出 Excel)
```

### 方式 2：修改 .env 後重新執行

1. 編輯 `.env` 檔案
2. 修改 `FILTER_MODE`、`FILTER_NAMES`、`TABLE_MODE`、`SINGLE_TABLE`
3. 執行 `python main.py`

### 方式 3：測試配置

```bash
# 測試 .env 配置是否正確
python test_new_features.py
```

---

## 📈 效能對照表

| 配置 | 資料筆數 | 執行時間 | 適用情境 |
|------|----------|----------|----------|
| year_only + all | ~1,000 | 30 秒 | 日常監控 |
| year_only + single | ~9 | 5 秒 | 快速測試 |
| limited (2 filters) + all | ~18,000 | 5 分鐘 | 學校級追蹤 |
| limited (3 filters) + all | ~50,000 | 15 分鐘 | 詳細分析 |
| all + all | ~數十萬 | 數小時 | ❌ 不建議 |

---

## 🛠️ 故障排除

### Q: 為什麼沒有查詢到資料？

A: 檢查 `FILTER_NAMES` 是否正確，參考 `.env` 中的 `PARAM_*` 列表

### Q: 如何知道某張表有哪些篩選器？

A: 使用 single 模式配合 FILTER_MODE=all，查看 log 輸出

```env
TABLE_MODE=single
SINGLE_TABLE=學1-1
FILTER_MODE=all
```

執行後會顯示：
```
[成功] 找到 5 個篩選器
[篩選器] 學年度 (ddlYearList): 9 個選項
[篩選器] 設立別 (ddlBuildTypeList): 2 個選項
...
```

### Q: 執行太慢怎麼辦？

A: 調整以下參數：

```env
# 減少並行執行緒數（降低伺服器負載）
MAX_WORKERS=3

# 增加延遲時間
DELAY=1.0

# 使用更精簡的篩選器模式
FILTER_MODE=year_only
```

---

## 📝 最佳實踐

1. ✅ **測試先行** - 先用 `TABLE_MODE=single` 測試單表
2. ✅ **漸進式增加** - 從 `year_only` → `limited` → `all`
3. ✅ **監控請求數** - 留意 log 中的 `[篩選]` 數量
4. ✅ **定期驗證** - 使用 validation 功能比對差異

---

## 📄 相關文件

- `ARCHITECTURE.md` - 系統架構設計
- `.env` - 環境配置檔
- `README.md` - 專案說明

---

最後更新：2026-02-09
