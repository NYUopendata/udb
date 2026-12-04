# Constraints And Risks

## 已驗證限制

### `report.web` 目前不是完整通用容器

- 只實作抓 `headers`
- filter / definition / result / pager 仍多為靜態範例
- 啟動報表 identity 仍寫死在 controller

### `Report.API` 目前尚未實體化

- `openapi.yaml` 雖然已給出雛型，但 repo 內還看不到對應實作
- 因此很多 migration 決策現在仍屬 target design，而非現況重構

## 設計約束

### 1. `report.web` 不應回頭長成報表知識中心

如果 filter、header、definition 又回寫到 cshtml 或 controller，架構會失敗。

### 2. API schema 必須穩定

容器型前端高度依賴 contract。若不同報表無法被穩定表示，UI 會被迫回到 per-report 特例處理。

### 3. 多層表頭需要正式 schema

目前 `HeaderHelper` 可計算 span，但前提是 API 已提供可遞迴解析的 header tree。

### 4. 下載流程不能只靠裸 URL

若未定義下載 token、檔案生命週期或 job 模型，後續安全與快取策略會很脆弱。

## 主要風險

### 風險 1: API contract 不夠通用

如果每張報表都需要不同前端特例，通用容器價值會下降。

### 風險 2: 舊系統欄位與新 API 欄位映射成本過高

舊報表資料、定義、標題、篩選條件可能散在不同層，集中到 `report.api` 需要一段整理成本。

### 風險 3: 先做 UI 再補 API

若先在 `report.web` 做大量靜態頁拼裝，會再次把報表知識固化在前端。

## 建議治理原則

- 任何新增報表能力先補 `report.api` contract，再補 `report.web`
- `report.web` 只允許容器、rendering、state orchestration 類邏輯
- 舊系統邏輯只允許藏在 `report.api` 或其 adapter 層後面
