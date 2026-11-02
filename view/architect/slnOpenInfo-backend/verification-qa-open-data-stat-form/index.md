# Verification Qa Open Data Stat Form

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatFormController.cs`
> 模式：`多檔`

## Overview

- 這是 `Verification` 群組中最複雜的主流程 controller。
- 除了主表清單，還帶有：
  - `Preview`
  - `Commit`
  - `Close`
  - `Download`
  - `ProxyReportRead`
  - `DefinitionFindAssembly`

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | context、責任、邊界、outcome、constraints |
| [flows.md](./flows.md) | 主清單、preview、commit、close、download 流程 |
| [structure.md](./structure.md) | public 介面、資料結構、相依 service |
| [rules.md](./rules.md) | 業務邏輯、禁止、條件、已知例外 |

## 閱讀順序

1. 先看 [context.md](./context.md) 了解主流程定位。
2. 再看 [flows.md](./flows.md) 抓住 `Preview / Commit / Close / Download` 行為。
3. 最後用 [structure.md](./structure.md) 和 [rules.md](./rules.md) 對照實際契約與限制。

*最後更新：2026-07-09*
