# 統計說明系統文檔索引

> 本目錄包含大專校院統計說明系統的完整技術文檔

## 📚 主要文檔

### 🌟 [統計說明JSON管理完整指南.md](統計說明JSON管理完整指南.md) ⭐ 推薦必讀

**完整的端到端流程指南**，包含：
- JSON 檔案結構與規範
- 從 C# 生成 JSON 的完整流程
- 報表資訊自動更新工具使用
- 完整工作流程與命令參考
- 常見問題與解決方案

**適合：** 所有開發者、維護者

---

## 🔧 功能模組文檔

### 1. JSON 定義與轉換

#### [DefinitionCollection_JSON_Usage.md](DefinitionCollection_JSON_Usage.md)
- JSON 定義檔案的使用方式
- 欄位結構與資料型別
- 實際範例與應用場景

#### [DefinitionCollectionConversionGuide.md](DefinitionCollectionConversionGuide.md)
- C# 到 JSON 的轉換指南
- 欄位對應規則
- 轉換工具說明

#### [JSON批次生成最佳實踐指南.md](JSON批次生成最佳實踐指南.md)
- 批次生成 JSON 的建議流程
- 效能優化與錯誤處理
- 自動化腳本範例

### 2. Excel 整合

#### [ExportExcel_JSON_Integration.md](ExportExcel_JSON_Integration.md)
- Excel 報表與 JSON 的整合
- 資料匯出與格式轉換
- ExportExcel 服務使用說明

---

## 🛠️ 工具程式

### [報表清單程式/](統計說明/報表清單程式/)

包含自動更新報表資訊的工具集：

| 工具 | 功能 |
|------|------|
| `報表清單_快速執行.py` | 更新 114 年度 JSON 的報表資訊 |
| `報表清單_113年度.py` | 更新 113 年度 JSON 的報表資訊 |
| `報表清單_互動版.py` | 互動式連線設定與更新 |
| `查詢報表群組.py` | 查詢報表群組資訊 |

📖 詳細使用說明：[報表清單程式/README.md](統計說明/報表清單程式/README.md)

---

## 📂 目錄結構

```
Docs/
├── 統計說明JSON管理完整指南.md          ⭐ 主要指南
├── README.md                            📋 本檔案
├── DefinitionCollection_JSON_Usage.md   JSON 使用說明
├── DefinitionCollectionConversionGuide.md  轉換指南
├── JSON批次生成最佳實踐指南.md          批次生成指南
├── ExportExcel_JSON_Integration.md      Excel 整合
├── code_review.md                       程式碼審查規範
├── StatStudentService.md                學生統計服務
├── SirdContinuingEducationAndExchangeStudent.md
├── sample-definition.json               範例檔案
├── sample-definition-with-nested-children.json
└── 統計說明/
    └── 報表清單程式/                    🛠️ 工具程式目錄
        ├── README.md
        ├── 報表清單_快速執行.py
        ├── 報表清單_113年度.py
        ├── 報表清單_互動版.py
        └── 查詢報表群組.py
```

---

## 🚀 快速開始

### 新手必讀流程

1. **了解系統架構** → 閱讀 [統計說明JSON管理完整指南.md](統計說明JSON管理完整指南.md)
2. **學習 JSON 結構** → 閱讀 [DefinitionCollection_JSON_Usage.md](DefinitionCollection_JSON_Usage.md)
3. **執行工具** → 參考 [報表清單程式/README.md](統計說明/報表清單程式/README.md)

### 常見任務快速索引

| 任務 | 參考文檔 | 章節 |
|------|----------|------|
| 新增 114 年度統計說明 | 統計說明JSON管理完整指南 | §5 完整工作流程 |
| 修改現有統計說明 | DefinitionCollectionConversionGuide | §3 轉換步驟 |
| 更新報表名稱 | 統計說明JSON管理完整指南 | §4 報表資訊自動更新 |
| JSON 格式錯誤排查 | 統計說明JSON管理完整指南 | §7 常見問題 Q1 |
| 資料庫連線問題 | 統計說明JSON管理完整指南 | §7 常見問題 Q2 |
| Excel 報表整合 | ExportExcel_JSON_Integration | 全文 |

---

## 🔗 相關資源

### 程式碼位置

- **JSON 檔案**：`../slnOpenInfo/Static/udata/json/`
- **C# 定義檔**：
  - 財務類：`../IP_Web.Domain.Finance/ServiceLayer/StatDefinition/`
  - 學生類：`../IP_Web.Domain.Student/ServiceLayer/StatDefinition/`
  - 教職類：`../IP_Web.Domain.Teacher/ServiceLayer/StatDefinition/`
- **轉換工具**：`../add_version_wrapper.py`

### 資料庫

- **資料庫名稱**：`IP_114_PRODUCTION`
- **報表主表**：`SBR_REPORT_DISPLAY`
- **連線資訊**：見各工具程式的 `DB_CONFIG`

---

## 📝 文檔維護

### 更新記錄

| 日期 | 更新內容 | 更新者 |
|------|----------|--------|
| 2025-11-26 | 建立統一文檔索引，整合所有工具與說明 | 開發團隊 |
| 2025-11-26 | 新增統計說明JSON管理完整指南 | 開發團隊 |
| 2025-11-25 | 更新 JSON 批次生成指南 | 開發團隊 |

### 貢獻指南

如需新增或修改文檔：

1. 確保內容與現有文檔不重複
2. 更新相關交叉引用連結
3. 在本 README 中新增索引項目
4. 更新「更新記錄」表格

---

## 💡 使用建議

### 文檔閱讀順序

**初次接觸系統：**
1. 統計說明JSON管理完整指南（了解全貌）
2. DefinitionCollection_JSON_Usage（了解 JSON 結構）
3. 報表清單程式/README（學習工具使用）

**日常維護工作：**
- 直接查閱「常見任務快速索引」找到對應文檔

**問題排查：**
- 統計說明JSON管理完整指南 → §7 常見問題

### 保持文檔同步

- 修改工具程式時，同步更新對應文檔
- 發現新問題時，補充到「常見問題」章節
- 流程變更時，更新工作流程圖

---

## 📧 聯絡資訊

如有疑問或建議，請聯繫開發團隊或提交 Issue。

---

**最後更新：2025-11-26**
