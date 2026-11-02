# Suitability Analysis

## 問題定義

這份分析要回答的是：

- 新架構是否適合報表系統
- 是否真的能減少舊架構中的大量 adapter
- 是否真的能降低深度繼承帶來的實作與理解門檻

## 結論

### 短結論

可適用，而且比舊架構更適合拿來降低複雜度。

### 但有前提

只有在以下前提成立時，這個結論才成立：

1. `report.web` 維持通用容器，不長出 per-report controller 家族
2. `report.api` 對外只暴露標準資源 contract，不把舊 `ReportBaseController<T>` / `ReadOnlyAppReportService<T>` 的泛型結構直接外漏
3. 舊系統的 adapter 被收斂在 API 內部，而不是分散到 web、API、每張報表專屬前端元件

## 為什麼舊架構門檻高

從既有 [slnOpenInfo-report-query/index.md](/home/cys/core/projects/程式碼/udb/view/architect/slnOpenInfo-report-query/index.md:1) 與 [dependencies.md](/home/cys/core/projects/程式碼/udb/view/architect/slnOpenInfo-report-query/dependencies.md:1) 可直接看到三個問題。

### 1. 一張報表不是一個資源，而是一串繼承鏈

典型鏈條是：

```text
Concrete Report Controller
-> ReportBaseController<TViewModel>
-> IReadOnlyAppService<TViewModel>
-> ReadOnlyAppReportService<TViewModel>
-> IReadOnlyReportService<TViewModel>
-> Domain Service
-> Repository / Provider
```

這代表新進開發者若只想改一張報表，仍要先理解一整串抽象層。

### 2. 同一張報表的知識分散

同一張報表的資訊可能散在：

- controller
- `ViewBag` 初始化
- definition collection
- export sheet header / column
- view model
- static json fallback
- repository 或 provider

這使得 adapter 很容易在各層重複生成。

### 3. UI 與報表知識高度耦合

舊架構不是「先有報表 contract，再 render UI」，而是 controller、partial、service 一起決定畫面怎麼長。這也是為什麼一新增報表就傾向複製既有 controller 與基底繼承模式。

## 新架構能減少什麼

## A. 減少 Web 層 adapter

新架構下，`report.web` 只處理：

- 初始化參數
- container state
- metadata render
- query interaction

它不再需要：

- 每張報表一個 controller
- 每張報表一份 `Initial()` 下拉資料裝配
- 每張報表一組 partial 差異處理

這會直接減少一大批 UI adapter。

## B. 減少繼承導向的變化點

舊架構的變化點常常藏在 override：

- `Initial()`
- `CardForm`
- `FormModel.*`
- `DefinitionCollection`

新架構若改成資源 contract，變化點就會轉成資料：

- filter schema
- header schema
- definition schema
- query schema

這比「每張報表 override 一個類別」更容易理解，也更適合降低門檻。

## C. 把 adapter 收斂到單一邊界

如果做得對，adapter 只需要存在於 `report.api` 的舊系統接軌層：

```text
old report service / repository
-> report.api internal adapter
-> standard API DTO
-> report.web generic renderer
```

這比舊架構在 controller、service、view、匯出邏輯各放一份 mapping 更單純。

## 仍然不會自動消失的複雜度

## 1. 舊資料來源差異不會憑空消失

舊系統有 150 張 controller，資料結構、查詢條件、定義來源都不一致。這些差異不會因為改名成 API 就自然統一。

所以新架構降低的是：

- 對外實作複雜度
- Web 層理解門檻
- 每張報表 UI 特例量

不是直接消滅所有 domain 差異。

## 2. API 內部仍需要 adapter

若要吃舊 `udb/slnOpenInfo` 報表邏輯，`report.api` 內部一定還是要有 adapter。

但差別在於：

- 舊架構：adapter 分散且多層
- 新架構：adapter 可以收斂成 API 內部的 anti-corruption layer

這種收斂是有價值的，因為其他人只要學 contract，不必學整個舊 inheritance tree。

## 3. 若 API 直接 mirror 舊泛型結構，複雜度會回流

最危險的失敗方式是：

- `report.api` 再做一套 `BaseReportApiController<T>`
- 每張報表再各自繼承
- 對外 schema 仍跟舊 ViewModel 形狀綁死

一旦這樣做，新的架構只是把舊繼承鏈搬家，門檻不會真正下降。

## 適用性的真正判斷標準

新架構適不適用，不是看它是不是 API，而是看它有沒有做到下面三件事。

### 1. 資源先行

每張報表先被定義成：

- `catalog`
- `filters`
- `headers`
- `definitions`
- `paged results`
- `downloads`

而不是先長 controller。

### 2. Web 無報表知識

`report.web` 不知道 `StatStudentController`、`ReportBaseController<T>`、`DefinitionCollection` 這些舊型別。

它只知道 API contract。

### 3. 內部差異，外部同構

API 內部可以很髒，但對外要乾淨。

也就是說，即使後面接的是舊 `ReadOnlyAppReportService<T>`、舊 repository、舊 static json，對外都要投影成同一種可理解的 API 形狀。

## 對降低門檻的實際效果

若依上面原則落地，對不同角色的門檻下降如下。

### 前端開發者

從：

- 必須理解報表 controller / partial / ViewBag

變成：

- 只要理解 API contract 與容器 state

### 新進後端開發者

從：

- 必須理解 deep inheritance + domain DLL + repository chain

變成：

- 先理解 `report.api` 對外 contract
- 需要深入舊系統時，再只進入特定 adapter

### 架構維護者

從：

- 每張報表擴充都容易複製一組 controller family

變成：

- 優先擴充 metadata 與 query contract

## 建議採用方式

新架構是適用的，但建議用「contract-first + thin-web + internal-adapter」模式落地。

### 最小可行做法

1. `report.web` 先完成外部參數啟動
2. `report.api` 先完成 categories / headers / filters / definitions
3. 再將舊報表查詢逐步封裝成 paged query
4. 舊系統 mapping 全部留在 `report.api` 內部

## 最終判斷

若目標是：

- 降低實作複雜度
- 降低其他人理解門檻
- 避免再擴散 deep inheritance

那麼這個新架構是適用的，而且方向正確。

真正要避免的不是「adapter 的存在」，而是「adapter 分散在多層、每張報表都各做一份」。新架構的價值正是在於把這些複雜度收斂到 `report.api` 內部，讓 `report.web` 與使用者只面對統一 contract。
