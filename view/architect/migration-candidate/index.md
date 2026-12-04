# Migration Candidate

## 定位

本目錄改為分析新的報表遷移架構：

- `report.web` 是通用報表容器
- `report.api` 是報表資源中心
- `openapi.yaml` 是 `report.api` 的雛型契約

這份分析不是描述舊 `slnOpenInfo` 報表系統本身，而是整理「新架構應該如何承接報表基本資料、選單、下載、查詢、分頁、資料、表格標題、定義」，並以目前兩個獨立 repo 的實際狀態為背景：

- `report.web`: `/home/cys/core/projects/程式碼/report.web`
- `Report.API`: `/home/cys/core/projects/程式碼/Report.API`

## 讀法

1. [overview.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/overview.md:1)
   整體遷移架構總覽與核心設計原則。
2. [current-state.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/current-state.md:1)
   已驗證的 repo 現況與目前雛型進度。
3. [runtime-model.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/runtime-model.md:1)
   一個報表即一組容器的 runtime 模型。
4. [api-resource-model.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/api-resource-model.md:1)
   `report.api` 應管理的資源面與 OpenAPI 對位。
5. [interaction-flows.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/interaction-flows.md:1)
   啟動、查詢、分頁、下載、定義與標題流程。
6. [suitability-analysis.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/suitability-analysis.md:1)
   評估新架構是否真的能降低舊系統 adapter 與深度繼承成本。
7. [adoption-decision-table.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/adoption-decision-table.md:1)
   一頁式採用判斷表，直接支援架構決策。
8. [composition-based-report-architecture.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/composition-based-report-architecture.md:1)
   以組合取代深度繼承的具體報表架構草案。
9. [smaple/index.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/smaple/index.md:1)
   sample 目錄，包含 `StatStudent` 的組合示範與 metadata 引用來源。
10. [implementation-order.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/implementation-order.md:1)
   composition 架構落地時的建議實作順序與完成條件。
11. [migration-phases.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/migration-phases.md:1)
   遷移分期與落地順序。
12. [constraints-and-risks.md](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/constraints-and-risks.md:1)
   現況限制、設計約束與主要風險。
13. [artifact.json](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/artifact.json:1)
   結構化 artifact 描述。
14. [openapi.yaml](/home/cys/core/projects/程式碼/udb/view/architect/migration-candidate/openapi.yaml:1)
   `report.api` 雛型契約原文。

## 核心結論

- 新架構的中心不是 controller 對 controller 遷移，而是把「報表畫面」重構成「容器 + 外部初始化參數 + API 資源」模式。
- `report.web` 應是無報表知識或僅極薄報表知識的通用殼層，根據外部參數決定要載入哪一份報表資源。
- `report.api` 才是報表系統的事實來源，必須統一定義：
  - 報表基本資料
  - 分類與選單
  - filters
  - headers
  - definitions
  - paged data
  - download/export metadata
- 以降低實作複雜度與新人門檻來看，新架構是可適用的，但前提是 `report.api` 只輸出標準 contract，而不是把舊系統 150 張報表各自的 inheritance 結構原封不動搬進 API。
- 目前 `report.web` 已有通用容器雛型，但還停在「首頁寫死抓一張報表 headers」的階段。
- 目前 `Report.API` 幾乎尚未 materialize，因此這份文件同時是 architecture overview 與 target blueprint。
