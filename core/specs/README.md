# Core Specs

`core/specs/` 保存正式規格與可被後續實作、測試、審查引用的定義。

需求尚在問題定義、範圍收斂、輸出物定義階段時，應先落在 `core/specs/`，而不是直接建立 `core/plans/`。

## Directory Layout

- `core/specs/prds/`
  - 保存正式 `PRD` 類 artifact
- `core/specs/contracts/`
  - 保存由 spec 推導出的結構與介面 contract
- `core/specs/testplans/`
  - 保存由 outcome / constraint / structure 推導出的 test plan 與 test cases
- `core/specs/tasks/`
  - 保存 task spec 類型的可執行葉節點
  - 已完成或歷史 task spec 移到 `core/specs/tasks/archived/`

## Usage Rules

- 新增 `PRD` 時，應建立於 `core/specs/prds/`
- 新增 `contract` 時，應建立於 `core/specs/contracts/`
- 新增 `test plan` 時，應建立於 `core/specs/testplans/`
- 新增 task spec 時，應建立於 `core/specs/tasks/`
- 不再建立 `core/spec/` 或 `core/spec/specs/` 這類重複巢狀結構
- `README.md` 僅作為結構導覽；正式 authority 仍以各 artifact 文件本身為準
