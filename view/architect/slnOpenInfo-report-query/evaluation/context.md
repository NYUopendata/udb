# 校務評鑑 Context

## Context

- 類別來源資料夾為 `slnOpenInfo/Controllers/Report/Evaluation`。
- 目前共 `5` 支 controller，主要沿用 `ReportBaseController<TViewModel>` 共通查詢框架。
- 對應 domain project 為 `IP_Web.Domain.Evaluation`。

## Responsibility

- 提供 `校務評鑑` 報表的篩選初始化、清單查詢、PartialRead、匯出。
- 將類別特有的 `DefinitionCollection`、ViewModel 與 service interface 掛入共通報表框架。

## Boundary

- 不逐支展開底層 SQL 或 repository query。
- 聚焦 controller、constructor 注入、`Initial()` 準備行為與可見相依鏈。

## Outcome

- 可把 `校務評鑑` 視為單一報表子群，而不是分散的 `5` 支獨立 controller。
- 可辨識這個類別的 domain/service/view model 命名族譜。

## Constraints

- 類別內大多數差異集中在 `Initial()`、`DefinitionCollection` 與 view partial 名稱。
- 真正查詢邏輯主要仍在下層 `ReadOnlyAppReportService` / domain service。

*最後更新：2026-07-09*
