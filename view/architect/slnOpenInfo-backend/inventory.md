# Backend Feature Inventory

> 用途：把 `slnOpenInfo/Areas/Backend/Controllers` 映射成 `view/architect` 目標資料夾名稱。

## Context

- 一個 controller 原則上一個功能資料夾。
- 若 controller 明顯屬於同一 bounded context，資料夾前綴沿用 area 子群組。
- 本檔只做命名與狀態盤點，不重複寫業務分析。

## 對照表

| controller | 群組 | 目標資料夾 | 狀態 |
|---|---|---|---|
| `HomeController` | root | `home-dashboard` | 已分析 |
| `Account/AccountController` | account | `account-login` | 已分析 |
| `ReportBaseSet/ReportDisplayController` | report-base-set | `report-base-set-report-display` | 已分析 |
| `ReportBaseSet/ReportDisplayContactController` | report-base-set | `report-base-set-report-display-contact` | 已分析 |
| `ReportBaseSet/ReportGroupController` | report-base-set | `report-base-set-report-group` | 已分析 |
| `ReportBaseSet/ReportImportController` | report-base-set | `report-base-set-report-import` | 已分析 |
| `ReportBaseSet/ReportOperatorController` | report-base-set | `report-base-set-report-operator` | 已分析 |
| `System/AccountingWebController` | system | `system-accounting-web` | 已分析 |
| `System/ComboBoxListController` | system | `system-combo-box-list` | 已分析 |
| `System/ComboBoxTypeController` | system | `system-combo-box-type` | 已分析 |
| `System/NoticeController` | system | `system-notice` | 已分析 |
| `System/PeriodController` | system | `system-period` | 已分析 |
| `System/SqcmUniversityController` | system | `system-sqcm-university` | 已分析 |
| `System/SwipEntityController` | system | `system-swip-entity` | 已分析 |
| `System/SysFileController` | system | `system-sys-file` | 已分析 |
| `System/SysFunctionController` | system | `system-sys-function` | 已分析 |
| `System/SysStepController` | system | `system-sys-step` | 已分析 |
| `System/SysStepUserController` | system | `system-sys-step-user` | 已分析 |
| `System/SystemDetailController` | system | `system-system-detail` | 已分析 |
| `System/UniversityMtlController` | system | `system-university-mtl` | 已分析 |
| `System/UserController` | system | `system-user-management` | 已分析 |
| `System/UserGroupController` | system | `system-user-group` | 已分析 |
| `System/UserGroupFunctionController` | system | `system-user-group-function` | 已分析 |
| `System/UserGroupMatchController` | system | `system-user-group-match` | 已分析 |
| `Verification/QaOpenDataCurrentStatusController` | verification | `verification-qa-open-data-current-status` | 已分析 |
| `Verification/QaOpenDataStatAuditResultController` | verification | `verification-qa-open-data-stat-audit-result` | 已分析 |
| `Verification/QaOpenDataStatFormController` | verification | `verification-qa-open-data-stat-form` | 已分析 |
| `Verification/QaOpendataStatAuditSignatureController` | verification | `verification-qa-opendata-stat-audit-signature` | 已分析 |
| `Verification/QcPublishedController` | verification | `verification-qc-published` | 已分析 |
| `Verification/QcPublishedErrorController` | verification | `verification-qc-published-error` | 已分析 |
| `Verification/QcTExpertiseErrorController` | verification | `verification-qc-t-expertise-error` | 已分析 |
| `Verification/QcTeacherExpertiseController` | verification | `verification-qc-teacher-expertise` | 已分析 |

## Constraints

- 命名使用小寫 kebab-case，避免 view 資料夾與 controller 名稱大小寫差異造成閱讀混亂。
- `QaOpenData` / `Qc*` 保留原縮寫，避免擅自語意翻譯。
- 待分析功能建立資料夾時，至少需含 `index.md`。

*最後更新：2026-07-08*
