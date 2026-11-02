# Verification Qa Opendata Stat Audit Signature

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpendataStatAuditSignatureController.cs`
> 模式：`多檔`

## Overview

- 這個功能除了主表清單，還包含檔案上傳、檔案數量 / 容量限制、目錄落地規則、`SYS_B_FILE` metadata 同步。
- 複雜度已超過單一摘要檔，所以拆成導引 + 細節檔。

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | context、責任、邊界、outcome、constraints |
| [flows.md](./flows.md) | 主清單與 `FileUpload`/`AddNewFile` 流程 |
| [structure.md](./structure.md) | public 介面、資料結構、路徑與相依 |
| [rules.md](./rules.md) | 業務邏輯、禁止、條件、已知例外 |

*最後更新：2026-07-09*
