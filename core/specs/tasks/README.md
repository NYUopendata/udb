# Core Specs Tasks

`core/specs/tasks/` 保存 task spec 類型的可執行葉節點。

規則：

- `task spec` 應定義 `goal`、`affected paths`、`allowed / forbidden changes`、`validation commands`
- 仍在執行中的 task spec 留在 `core/specs/tasks/`
- 已完成或歷史 task spec 移到 `core/specs/tasks/archived/`
