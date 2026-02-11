# .env 配置範例總結

## ⚠️ 重要配置說明

### BASE_URL 設定（必須正確）

```env
# ✅ 正確：必須指向包含類別清單的頁面
BASE_URL=http://140.125.243.117:5375/udata/ReportCategories

# ❌ 錯誤：不能使用首頁，首頁沒有類別連結
BASE_URL=http://140.125.243.117:5375
```

**原因：** 
- 程式需要從 `BASE_URL` 抓取類別清單（學生類、教職類等）
- 首頁（`/`）沒有 `DetailReportList` 連結
- 只有 `/udata/ReportCategories` 頁面才有類別連結

**錯誤症狀：**
```
[失敗] 找不到類別連結
[失敗] 無法取得表冊清單
總表冊數: 0
```

**解決方法：** 確保 `BASE_URL` 指向 `/udata/ReportCategories` 頁面

---

## 🎯 使用情境與對應配置

### 情境 1：日常監控（預設，最快）

**需求：** 每天定時抓取所有表冊的年度資料，用於變化監控

```env
BASE_URL=http://140.125.243.117:5375/udata/ReportCategories
FILTER_MODE=year_only
YEAR_FILTER_NAME=ddlYearList
TABLE_MODE=all
```

**產出：** ~1,000 筆（118 表 × 9 年度）  
**時間：** ~30 秒

---

### 情境 2：學校層級追蹤

**需求：** 追蹤各學校的資料變化

```env
BASE_URL=http://140.125.243.117:5375/udata/ReportCategories
FILTER_MODE=limited
FILTER_NAMES=ddlYearList,ddluniversityList
TABLE_MODE=all
```

**產出：** ~18,000 筆（118 表 × 156）  
**時間：** ~5 分鐘

---

### 情境 3：單表測試

**需求：** 測試特定表冊的爬蟲邏輯

```env
BASE_URL=http://140.125.243.117:5375/udata/ReportCategories
FILTER_MODE=year_only
YEAR_FILTER_NAME=ddlYearList
TABLE_MODE=single
SINGLE_TABLE=學1-1
```

**產出：** ~9 筆（1 表 × 9 年度）  
**時間：** <5 秒

---
### 情境 4：單表 + 多維度

**需求：** 詳細分析特定表冊（如學1-1）的各維度資料

```env
FILTER_MODE=limited
FILTER_NAMES=ddlYearList,ddluniversityList,ddlEduSystem
TABLE_MODE=single
SINGLE_TABLE=學1-1
```

**產出：** ~1,600 筆（1 表 × 9 年 × 147 校 × 10 學制 的組合）  
**時間：** ~2 分鐘

---

### 情境 5：特定類別表冊

**需求：** 只查詢財務類表冊

```env
FILTER_MODE=year_only
TABLE_MODE=single
SINGLE_TABLE=財
```

**產出：** 所有財務類表冊的年度資料  
**時間：** ~3 秒

---

## 📊 常用 FILTER_NAMES 組合

### 2 個篩選器

```env
# 年度 + 學校（最常用）
FILTER_NAMES=ddlYearList,ddluniversityList

# 年度 + 設立別
FILTER_NAMES=ddlYearList,ddlBuildTypeList

# 年度 + 學校類別
FILTER_NAMES=ddlYearList,ddlUniversityType

# 年度 + 學期
FILTER_NAMES=ddlYearList,ddlSemesterList
```

### 3 個篩選器

```env
# 年度 + 設立別 + 學校類別
FILTER_NAMES=ddlYearList,ddlBuildTypeList,ddlUniversityType

# 年度 + 學校 + 學制
FILTER_NAMES=ddlYearList,ddluniversityList,ddlEduSystem

# 年度 + 學校 + 學期
FILTER_NAMES=ddlYearList,ddluniversityList,ddlSemesterList
```

---

## 🏷️ 常用 SINGLE_TABLE 關鍵字

### 精確匹配

```env
SINGLE_TABLE=學1-1    # 只匹配學1-1表
SINGLE_TABLE=教1     # 只匹配教1表
SINGLE_TABLE=財1-1   # 只匹配財1-1表
```

### 模糊匹配

```env
SINGLE_TABLE=學生     # 所有包含「學生」的表冊
SINGLE_TABLE=教師     # 所有包含「教師」的表冊
SINGLE_TABLE=財務     # 所有包含「財務」的表冊
SINGLE_TABLE=以「校」  # 所有以校為統計單位的表冊
SINGLE_TABLE=以「系(所)」  # 所有以系所為統計單位的表冊
```

---

## ⚡ 效能參考

| 篩選器數量 | 表冊數量 | 預估筆數 | 預估時間 |
|-----------|---------|---------|---------|
| 1 (年度) | 1 | 9 | 5 秒 |
| 1 (年度) | 118 | 1,000 | 30 秒 |
| 2 (年+校) | 1 | 156 | 30 秒 |
| 2 (年+校) | 118 | 18,000 | 5 分鐘 |
| 3 (年+校+類) | 1 | 470 | 1 分鐘 |
| 3 (年+校+類) | 118 | 55,000 | 15 分鐘 |

---

## 🎛️ 快速切換配置

### 開發/測試階段

```env
# 快速迭代測試
TABLE_MODE=single
SINGLE_TABLE=學1-1
FILTER_MODE=year_only
MAX_WORKERS=1
DELAY=0.1
```

### 生產環境

```env
# 穩定運行
TABLE_MODE=all
FILTER_MODE=year_only
MAX_WORKERS=5
DELAY=0.5
```

### 詳細分析

```env
# 完整資料
TABLE_MODE=all
FILTER_MODE=limited
FILTER_NAMES=ddlYearList,ddluniversityList
MAX_WORKERS=3
DELAY=1.0
```

---

## 📝 修改步驟

1. 打開 `.env` 檔案
2. 修改對應設定值
3. 儲存檔案
4. 執行 `python main.py`

---

## 🔗 相關檔案

- `.env` - 配置檔（請直接修改此檔）
- `FILTER_CONFIG_GUIDE.md` - 完整設定指南
- `test_new_features.py` - 測試配置是否正確
- `test_single_table.py` - 測試單表模式

---

**最後更新：** 2026-02-09
