# 校務評鑑 Report Query

> 範圍：`slnOpenInfo/Controllers/Report/Evaluation`
> 模式：`多檔`

## Overview

- 這份 artifact 聚焦 `校務評鑑` 報表 controller 群。
- 目前共 `5` 支 controller，其中 `ReportBaseController` 家族 `5` 支。
- 評鑑類報表數量較少，但有 `InstitutionalEvaluationCycle1Controller` 額外暴露偵錯與 TestExport action。

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | 類別定位、責任、邊界與成果 |
| [flows.md](./flows.md) | 類別共通查詢、匯出、初始化流程 |
| [structure.md](./structure.md) | controller 家族、共通欄位與代表性結構 |
| [rules.md](./rules.md) | 類別規則、例外與限制 |
| [dependencies.md](./dependencies.md) | 類別內 controller 對 service/domain 的相依鏈 |
| [inventory.md](./inventory.md) | 類別內全部 controller 清單 |
| [artifact.json](./artifact.json) | 這份類別 artifact 的 JSON 實例 |

## 閱讀順序

1. 先看 [context.md](./context.md) 了解這類報表的邊界。
2. 再看 [structure.md](./structure.md) 掌握 controller 模板與代表性差異。
3. 深入時看 [dependencies.md](./dependencies.md) 與 [inventory.md](./inventory.md)。

*最後更新：2026-07-09*
