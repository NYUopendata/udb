# OpenInfo 系統架構地圖提案

## 目標
- 建立 OpenInfo 專案系統架構地圖
- 從 controller 起點掃描 `.cs` 與 `.cshtml`
- 只涵蓋 `slnOpenInfo/OpenInfo.csproj` 的 `ProjectReference` 相關專案

## 掃描範圍
- `slnOpenInfo/Controllers/**` 與 `slnOpenInfo/Areas/**/Controllers/**`
- 由 controller 追到的所有 `.cs` 與 `.cshtml`
- `ProjectReference` 清單內專案的所有 `.cs`（與其被引用關聯）

## 輸出規則
- 輸出目錄：`Docs/Architecture/map`
- 檔名：原檔名 + `.md`（不保留相對路徑）
- 若有檔名衝突：在檔名後加數字序號（例如 `HomeController_2.md`）
- 每個 `.md` 內含原始路徑（第一行標註）

## 內容格式（每檔）
- 參考（using/引用）
- 命名空間
- 類別與繼承
- 屬性
- 函式
  - 實作說明：條列式、每行不超過 30 字
  - 不紀錄實體程式碼
- `.cshtml`：只列出使用的 section / partial view / layout，清楚標示上下層關係

## 產出順序
1) Controller `.cs`
2) Controller 引用的 `.cs`
3) ProjectReference 內專案 `.cs`
4) `.cshtml`
