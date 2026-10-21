# 研4 智慧財產權運用金額：七階段契約

目前版本 1.1.0；機器契約為 [contract-1.1.0.yaml](contract-1.1.0.yaml)，案例為 [business.feature.md](business.feature.md)。1.0.0 contract／Expected 保留為歷史基準，不覆寫。正式 schema／reference 尚未驗證。

## 已核准邊界

沿用 kernal 既有七階段 definition 及唯一 TrackedPipelineExecutor；不新增 Builder、Executor 或第八階段。框架擴充另見 [kernal #26](https://github.com/NYUopendata/kernal/issues/26)，不是本表冊前置條件。原有業務警告不阻擋匯入。

## 資料與職責

```text
原始 Excel（唯讀）→ 共用正規化工具 → normalized Excel＋manifest
  → ReadSource：核對來源、讀資料與學校對照快照
  → Validate：來源規格、必要欄位與資料結構
  → ApplyBusinessRules：依年度／學校／代表單位組合資料、產生警告
  → ShapeTarget：每組四種方式 × 十一機關 → 44筆目標事實
  → PrepareWrite：資料庫欄位模型、容量與批次稽核時間
  → Commit：單一 persistence port → JSON 或 MSSQL adapter
  → ProjectResult：筆數、寫入結果、trace、warnings
```

業務模型每組包含十一機關，各自持有現金、股數、股價、其他金額與其他說明。說明不是數值；股價不乘股數，其他金額不從其他欄重算。五種來源列合併為四種持久化方式；各欄保留原始座標，供警告及驗收追溯。

同校不同代表單位不能合併；年度取來源欄位，不取檔名。配對不依來源列順序的設計屬於已核准的舊 handler 行為修正（D01）。重複或缺列、未知方式拒絕匯入而不覆蓋／補零，亦已核准（D02）。

## 警告與失敗

三項警告保留舊有條件：其他金額大於零而說明為 null、空字串或 `-`；股數大於零而股價為零；股價大於零而股數為零。說明文字 `0` 不擅自視為空。警告只附加資訊，不修改原值，不進入 Seed 的阻斷錯誤通道。

已核准傳遞方式（D04）：Rules 產出不可變 warnings，由本表冊 Rules wrapper 在成功時保存到每次 Import 新建的 report-local state；成功路徑亦透過各資料封包傳遞。Seed 失敗時 ProjectResult 不會執行，因此 importer 既有失敗投影分支必須讀取 warning snapshot，一併輸出先前警告。這不是第二個執行入口；不修改共用 Accounting context，也不讓純業務規則直接修改執行狀態。

stdout 輸出單一 JSON summary；持久化 JSON 仍由 provider 寫檔。成功即使有警告仍 exit 0；匯入／寫入失敗 exit 2。參數解析退出政策沿既有 CLI，不能以錯誤訊息檔案代替失敗狀態。

## Schema 限制

版本化 DDL 有16欄，DOLLAR 為 numeric(20,2)，不是整數金額。金額模型、計算、驗證及SQL傳值使用 decimal。僅原始 numeric 儲存格，在 ReadSource 依已核准的舊 NPOI／.NET Framework binary64→G15 文字語意取值；原始文字不套用。之後無法精確表示兩位小數時仍拒絕，不全面四捨五入。

共用 normalizer 保留原始 XML 字面值；ReadSource 以 hash 綁定的原檔核對 sheet、header、row coordinates 及 raw cell 完全一致，才能按原始型別轉換。原檔、manifest 與驗收 numeric-source-evidence 保留原始座標／數值與轉換結果。

RPT_SEQ 宣告 INT PK，但沒有 identity 或 collation metadata；不能據此斷言正式表有／無 identity。使用者已明示核准離線 IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS 及模擬學校對照；SQL adapter 必須確認目標符合該技術契約才配業務 key，不自行配 RPT_SEQ。正式資料庫不在本次查詢範圍。

寫入前須核對全部16欄的名稱、順序、型別、長度、precision／scale、nullability、identity、文字 code page 與 computed 狀態。DOLLAR 僅接受同義的 numeric(20,2)／decimal(20,2)，不得由目標型別隱含捨入。任何不符均回報 TargetSchemaMismatch，且不得配置業務序號、bulk 寫入或提交交易。

## 審查與版本

0.2.0 核准 D01、D02、D04；1.0.0 補來源證據及 D03 離線設定，允許依序骨架／RED／expected graph／填充／observed graph／GREEN／離線驗收。鎖版不是完成；正式 schema 與reference驗收不得以本輪模擬證據代替。
