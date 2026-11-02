# slnOpenInfo Backend Architect View

> 範圍：`slnOpenInfo/Areas/Backend`
> 目標：每個後端功能以獨立資料夾整理進入點、流程、業務邏輯與公開結構。

## Context

- Backend area 以 ASP.NET MVC Controller 為功能入口。
- 多數 `System/*` controller 繼承 `FilterFormBaseController` 或 `EditFormBaseController`，因此公開行為不只在子類別，還包含基底的 `Index / Read / Filter / AddNew / Edit / Delete`。
- 本目錄已完成 `Areas/Backend` controller 對應功能盤點；複雜功能改採多檔拆解，避免所有內容壓在單一摘要頁。

## 責任

- 將 controller-based 功能切成可閱讀的架構視圖。
- 讓後續分析可沿用同一節點卡與章節結構。
- 保留「已完成 / 待分析」清單，避免重複盤點。

## 邊界

- 只分析 `Areas/Backend` 入口與其直接對應的 service / view model / 基底控制器行為。
- 不延伸到未讀取的 SQL、前端 js 或外部系統契約細節。
- Mermaid 僅表達業務流與控制流，不宣稱為正式 BPMN。

## 功能導引

說明：

- `單檔`：功能目前集中在單一 `index.md`。
- `多檔`：`index.md` 只做導引，細節拆到同資料夾其他 markdown。

| 功能資料夾 | 狀態 | 主要入口 | 說明 |
|---|---|---|---|
| [`account-login`](./account-login/index.md) | 已分析 / 單檔 | `Controllers/Account/AccountController.cs` | 登入、登出、變更密碼 |
| [`home-dashboard`](./home-dashboard/index.md) | 已分析 / 單檔 | `Controllers/HomeController.cs` | 後台首頁與操作手冊下載 |
| [`system-user-group`](./system-user-group/index.md) | 已分析 / 單檔 | `Controllers/System/UserGroupController.cs` | 使用者群組主檔 |
| [`system-user-group-function`](./system-user-group-function/index.md) | 已分析 / 單檔 | `Controllers/System/UserGroupFunctionController.cs` | 群組與功能授權對應 |
| [`system-user-group-match`](./system-user-group-match/index.md) | 已分析 / 單檔 | `Controllers/System/UserGroupMatchController.cs` | 群組與使用者對應 detail |
| [`system-sys-function`](./system-sys-function/index.md) | 已分析 / 單檔 | `Controllers/System/SysFunctionController.cs` | 功能節點與 menu 基礎資料 |
| [`system-combo-box-type`](./system-combo-box-type/index.md) | 已分析 / 單檔 | `Controllers/System/ComboBoxTypeController.cs` | 下拉清單分類主檔 |
| [`system-combo-box-list`](./system-combo-box-list/index.md) | 已分析 / 單檔 | `Controllers/System/ComboBoxListController.cs` | 下拉清單分類項目 detail |
| [`system-period`](./system-period/index.md) | 已分析 / 單檔 | `Controllers/System/PeriodController.cs` | 學年學期主檔 |
| [`system-notice`](./system-notice/index.md) | 已分析 / 單檔 | `Controllers/System/NoticeController.cs` | 公告內容與站台篩選 |
| [`system-system-detail`](./system-system-detail/index.md) | 已分析 / 單檔 | `Controllers/System/SystemDetailController.cs` | 整合學制設定 |
| [`system-sys-step`](./system-sys-step/index.md) | 已分析 / 單檔 | `Controllers/System/SysStepController.cs` | 站點 / 步驟主檔 |
| [`system-sys-step-user`](./system-sys-step-user/index.md) | 已分析 / 單檔 | `Controllers/System/SysStepUserController.cs` | 步驟對應使用者 detail |
| [`system-accounting-web`](./system-accounting-web/index.md) | 已分析 / 單檔 | `Controllers/System/AccountingWebController.cs` | 會計處網址設定 |
| [`system-sqcm-university`](./system-sqcm-university/index.md) | 已分析 / 單檔 | `Controllers/System/SqcmUniversityController.cs` | 學校檢測資料設定 |
| [`system-swip-entity`](./system-swip-entity/index.md) | 已分析 / 單檔 | `Controllers/System/SwipEntityController.cs` | 學校 DIP / 檢核實體設定 |
| [`system-sys-file`](./system-sys-file/index.md) | 已分析 / 單檔 | `Controllers/System/SysFileController.cs` | 檔案清單 detail |
| [`system-university-mtl`](./system-university-mtl/index.md) | 已分析 / 單檔 | `Controllers/System/UniversityMtlController.cs` | 學校基本資料主檔 |
| [`system-user-management`](./system-user-management/index.md) | 已分析 / 多檔 | `Controllers/System/UserController.cs` | 使用者清單、篩選、CRUD、權限重置、寄信 |
| [`verification-qa-open-data-current-status`](./verification-qa-open-data-current-status/index.md) | 已分析 / 單檔 | `Controllers/Verification/QaOpenDataCurrentStatusController.cs` | 資訊公開檢核進度與提醒 |
| [`verification-qa-open-data-stat-audit-result`](./verification-qa-open-data-stat-audit-result/index.md) | 已分析 / 單檔 | `Controllers/Verification/QaOpenDataStatAuditResultController.cs` | 檢核結果 detail |
| [`verification-qa-open-data-stat-form`](./verification-qa-open-data-stat-form/index.md) | 已分析 / 多檔 | `Controllers/Verification/QaOpenDataStatFormController.cs` | 資訊公開檢核主流程 |
| [`verification-qa-opendata-stat-audit-signature`](./verification-qa-opendata-stat-audit-signature/index.md) | 已分析 / 多檔 | `Controllers/Verification/QaOpendataStatAuditSignatureController.cs` | 核章簽名檔上傳 |
| [`verification-qc-published`](./verification-qc-published/index.md) | 已分析 / 多檔 | `Controllers/Verification/QcPublishedController.cs` | 出版品檢核 |
| [`verification-qc-published-error`](./verification-qc-published-error/index.md) | 已分析 / 單檔 | `Controllers/Verification/QcPublishedErrorController.cs` | 出版品錯誤項目 |
| [`verification-qc-t-expertise-error`](./verification-qc-t-expertise-error/index.md) | 已分析 / 單檔 | `Controllers/Verification/QcTExpertiseErrorController.cs` | 教師專長錯誤明細 |
| [`verification-qc-teacher-expertise`](./verification-qc-teacher-expertise/index.md) | 已分析 / 單檔 | `Controllers/Verification/QcTeacherExpertiseController.cs` | 教師學術專長檢核 |
| [`report-base-set-report-display`](./report-base-set-report-display/index.md) | 已分析 / 多檔 | `Controllers/ReportBaseSet/ReportDisplayController.cs` | 表冊主檔與快取清除 |
| [`report-base-set-report-display-contact`](./report-base-set-report-display-contact/index.md) | 已分析 / 單檔 | `Controllers/ReportBaseSet/ReportDisplayContactController.cs` | 表冊聯絡窗口 detail |
| [`report-base-set-report-group`](./report-base-set-report-group/index.md) | 已分析 / 單檔 | `Controllers/ReportBaseSet/ReportGroupController.cs` | 表冊群組主檔 |
| [`report-base-set-report-import`](./report-base-set-report-import/index.md) | 已分析 / 單檔 | `Controllers/ReportBaseSet/ReportImportController.cs` | 匯入格式主檔 |
| [`report-base-set-report-operator`](./report-base-set-report-operator/index.md) | 已分析 / 單檔 | `Controllers/ReportBaseSet/ReportOperatorController.cs` | 表冊操作者 detail |
| [`inventory`](./inventory.md) | 已建立 | `Controllers/*` | controller 與目標資料夾命名對照 |

## 流程節點卡約定

| node_id | node_name | template 對照 | 說明 |
|---|---|---|---|
| `N1` | Entry | `Context` | HTTP 入口、權限屬性、路由與使用情境 |
| `N2` | Request Validation | `Checks` | ModelState、主鍵、分頁、JSON 格式等前置檢查 |
| `N3` | Service Execution | `Success / Failure Outcome` | service 查詢、狀態更新、寄信、登入簽章 |
| `N4` | Projection | `Evidence Output` | View、PartialView、Json、Redirect、File |
| `N5` | Follow-up | `Next Action Rules` | 成功後下一步、失敗回退、人工作業 |

## 拆檔規則

1. 複雜功能的 `index.md` 只保留定位、檔案地圖與閱讀順序。
2. 細節拆到 `context.md`、`flows.md`、`structure.md`、`rules.md` 或其他語意清楚的子檔。
3. 若後續補深單檔功能，優先沿用這個多檔模式，而不是把所有內容塞回 `index.md`。

## 來源

- `slnOpenInfo/Areas/Backend/Controllers`
- `slnOpenInfo/Controllers/ReportBase`
- `IP_Web.Service.*`
- `../Agent/view/dev/hardware-one-click-test-node-card-template.md`
- `../AssistiveDevice-Management-System/core/knowledge/process-analysis/重新規劃共識會議/*`

*最後更新：2026-07-08*
