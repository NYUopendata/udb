# Report Base Set Report Display

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/ReportBaseSet/ReportDisplayController.cs`
> 模式：`多檔`

## Overview

- 這個功能同時承擔表冊主檔維護、filter、完整頁 CRUD 與快取清除。
- 又是 `ReportDisplayContact` / `ReportOperator` 的 master，所以適合拆成多檔而不是單一摘要。

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | context、責任、邊界、outcome、constraints |
| [flows.md](./flows.md) | 清單、filter、CRUD、RemoveCache、ClearCache 流程 |
| [structure.md](./structure.md) | public 介面、資料結構、相關 detail 關聯 |
| [rules.md](./rules.md) | 業務邏輯、禁止、條件、已知例外 |

## 閱讀順序

1. 先看 [context.md](./context.md) 了解它為何同時是主檔與 detail master。
2. 再看 [flows.md](./flows.md) 掌握 filter、CRUD、快取清除等操作線。
3. 最後用 [structure.md](./structure.md) 與 [rules.md](./rules.md) 交叉確認契約與限制。

*最後更新：2026-07-09*
