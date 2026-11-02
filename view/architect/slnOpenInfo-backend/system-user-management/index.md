# System User Management

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/UserController.cs`
> 模式：`多檔`

## Overview

- 這是後台使用者主檔維護。
- 複雜度來源不只在 controller 本身，還包含：
  - `FilterFormBaseController` / `EditFormBaseController`
  - `ISysUserService` 的密碼、鎖定、寄信與權限切換
  - `SysUserGroupMatch` join 篩選

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | context、責任、邊界、outcome、constraints |
| [flows.md](./flows.md) | 使用者清單 / CRUD / 特殊動作流程與節點卡 |
| [structure.md](./structure.md) | public 介面、資料結構、基底 controller 對外行為 |
| [rules.md](./rules.md) | 業務邏輯、禁止、條件、已知例外 |

## 閱讀順序

1. 先看 [context.md](./context.md) 了解功能定位。
2. 再看 [flows.md](./flows.md) 掌握 CRUD、篩選、寄信、權限重置流程。
3. 最後用 [structure.md](./structure.md) 與 [rules.md](./rules.md) 對照介面與商業規則。

*最後更新：2026-07-09*
