# 教職類 Rules

## 共通規則

- controller 本身多半不是查詢主體，核心規則仍在 domain/service layer。
- `Initial()` 主要負責篩選下拉與 `FormModel.Entity` 初始值。
- `DefinitionCollection` 影響統計說明、輸出欄位語意與部分 TourCard 行為。

## 類別限制

- 原始碼資料夾拼字為 `Teahcer`，但語意上代表 teacher/教職類；大量報表圍繞專兼任、鐘點、升等、聘任。
- 若類別內有特殊 debug/export action，應視為個別 controller 擴充，而不是全類別共同能力。

## 例外

- 若某支 controller 覆寫 `FilterExecuting` 或新增 debug action，代表它偏離薄封裝模板，應優先個別複查。

*最後更新：2026-07-09*
