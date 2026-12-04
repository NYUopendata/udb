# Adoption Decision Table

## 決策結論

建議採用，但必須附帶架構護欄。

如果只是把舊報表系統搬成另一套 controller/base class 繼承樹，則不建議採用，因為那不會降低複雜度。

## 一頁判斷表

| 面向 | 判斷問題 | 建議答案 | 理由 |
|---|---|---|---|
| 架構方向 | 是否採用 `report.web -> report.api` | `Yes` | 對外可把報表系統整理成統一 contract，降低 Web 層耦合 |
| Web 角色 | `report.web` 是否應維持通用容器 | `Must` | 若 Web 長出 per-report controller，複雜度會回流 |
| API 角色 | `report.api` 是否應作為唯一報表資源中心 | `Must` | filters / headers / definitions / data / download 必須有單一事實來源 |
| 舊系統接軌 | 是否允許保留舊 service/repository | `Yes, internal only` | 可降低重寫成本，但只能藏在 API 內部 adapter 層 |
| Adapter 策略 | 是否允許 adapter 存在 | `Yes, but centralized` | 重點不是零 adapter，而是單點收斂 |
| 繼承策略 | 是否允許再建立新一套 deep inheritance API base classes | `No` | 否則只是把舊問題搬進新架構 |
| Web 特例 | 是否允許每張報表客製 partial / hard-coded filter | `No, except temporary spike` | 這會破壞通用容器目標 |
| API contract | 是否應先定義 categories / filters / headers / definitions / paged results | `Yes` | contract-first 才能壓低後續理解成本 |
| 導入方式 | 是否應一次搬完全部報表 | `No` | 應分期導入，先 metadata，後 query/export |
| 新人門檻 | 此架構是否可降低他人進入門檻 | `Yes, if contract is stable` | 其他人只需學 API contract 與容器 state |

## 採用條件

只有同時滿足以下條件，才算值得採用：

1. `report.web` 只持有容器、rendering、state orchestration。
2. `report.api` 對外輸出穩定且一致的報表 contract。
3. 舊 `udb/slnOpenInfo` 差異被收斂在 API 內部 adapter。
4. 新報表擴充優先改 metadata / query contract，而不是新增 controller 家族。

## 不採用條件

若出現以下任何一項，代表這個新架構正在失敗：

1. `report.web` 又開始新增每張報表專屬 controller 或 view family。
2. `report.api` 對不同報表輸出完全不同且無法抽象的 response shape。
3. 舊 `ReportBaseController<T>`、`ReadOnlyAppReportService<T>`、`ViewBag` 模式被直接 mirror 到新 API。
4. 同一份 mapping 邏輯同時存在於 Web、API 與舊系統三邊。

## 預期收益

若正確採用，預期收益如下：

- Web 層不再需要每張報表各做一份組裝。
- 新人先學 contract，不必先學舊 inheritance tree。
- 報表 metadata、定義、表頭、查詢、下載都有統一入口。
- 舊系統替換可在 API 內部逐步進行，不強迫同步改 UI。

## 主要代價

採用這個架構仍然有成本：

- `report.api` 前期 contract 設計成本較高。
- 舊報表差異需要整理成標準資源模型。
- 初期會同時維護舊報表邏輯與新 API adapter。

## 建議決策

### 建議採用

適用情境：

- 目標是長期降低複雜度
- 想讓更多人能參與報表開發
- 願意投資在 API contract 與 adapter 收斂

### 不建議採用

不適用情境：

- 只是短期把 1 到 2 張報表快速上線
- 團隊不打算整理 contract，只想複製舊模式
- API 層沒有能力承接舊系統差異

## 最終一句話

這個新架構值得採用，但前提不是「改用 API」，而是「把報表知識標準化並集中到 API，讓 Web 退化成真正的通用容器」。
