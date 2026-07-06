# Core Plans

`core/plans/` 保存正式維護的執行計畫物件。

只有當需求已經完成 `issue -> PRD / spec -> contract / test plan` 收斂，並具備可執行邊界、責任分工、驗證方式與排程語義後，才應進入 `core/plans/`。

規則：

- 仍在使用中的 plan 留在 `core/plans/`
- 已完成、已取消或僅需保留歷史脈絡的 plan 移到 `core/plans/archived/`
- 內容較大的 plan 應使用 `<plan-id>/index.md` 搭配分檔章節，並以 `index.md` 作為唯一入口與狀態判定來源
