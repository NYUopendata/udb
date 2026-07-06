# Core

`core/` 是正式可維護的共識層，也是人與 Agent 可引用的主要單一真相來源。

這一層承載：

- 正式決策
- 正式規格
- 正式計畫
- 正式進度狀態
- 邊界與限制
- 驗證證據
- 運作知識
- lessons learned
- 可重用知識資產

規則：

- 可被引用、驗證、維護
- 必須有 owner、status、source chain
- 可處於 `draft`，但語義上已屬於正式維護物件
- `view/` 只能從這一層投影，不得反向成為 authority
- `plans/`、`progress/` 與 `specs/tasks/` 需要以 `archived/` 區分目前入口與歷史封存
