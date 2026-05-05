# OpenData Release Lifecycle Review Assessment

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-05
- Scope: System Architecture, PO, and QA assessment of the proposed lifecycle model.

## 1. System Architecture Assessment

Verdict: 使用者描述的主要方向正確，但 domain 數量需要修正。

正確項目：

- raw data table 應作為中介資料層。
- raw data table 需要匯入批次與資料版本識別。
- 外部 read-only 不應直接讀 raw data table。
- SQL view 不應作為正式發布 SSOT。
- 發布結果應 materialize 成外部 read-only table。
- 需要新增 lifecycle tables 串接現有 SBR、QA、SWIP、pipeline。

需要修正：

- 不是新增「第三個 domain」。既有至少有 data pipeline、report metadata、QA/audit、legacy workflow 四個邊界；新增的是第五個補強邊界，也就是 `OpenData Release Lifecycle`。
- `SBR_REPORT_DISPLAY*` 不應只當畫面顯示設定，應投影成 report definition version。
- `QA_OPENDATA_STAT_*` 與 `SWIP_ENTITY` 不能只以目前 processing/finish 狀態推論資料生命週期，必須綁定 dataset version。
- `ACTIVE` 不能再被用來推論「目前公開版」。
- business key 必須成為 report definition version 的一部分，否則無法判斷 2025-12-06 舊匯入與本次重匯是否代表同一筆業務資料。
- release publisher 必須有唯一性 gate，否則 material table 仍可能把同一 business key 發布兩次。

Architecture recommendation:

- 短期用 nullable 欄位與 bridge tables 兼容 legacy。
- 中期讓 release publisher 產生 material tables。
- 長期讓外部查詢全部讀 material tables 或 compatibility views。

## 2. PO Assessment

Verdict: 產品語意應以「資料版本、表冊版本、發布版本」三個 business terms 管理。

PO 需要看到：

- 哪個學年度/期別開放收件。
- 哪張表冊使用哪個表冊定義版本。
- 哪個資料單位提交了第幾版資料。
- 哪些錯誤被退回、何時修正、修正後是哪一版。
- 內部人員核可的是哪一版。
- 校方核可的是哪一版。
- 哪個發布批次採用哪些資料版本。
- 哪一天對外發布。
- 發布後若修正，是新 release 還是 rollback。
- 重複匯入時，是拒絕重複資料，還是把新 dataset version 視為修正版並取代舊版。

PO 不應再透過下列技術狀態判斷公開資料：

- `ACTIVE = 'Y'`
- `SERIAL_KEY + 1`
- SQL view 查到的目前資料
- raw table 最新寫入時間

## 3. QA Assessment

Verdict: QA 會要求 raw、review、release、public material table 分離，否則無法證明發布邊界。

QA acceptance must prove:

- 每次匯入都有 `IMPORT_BATCH_KEY`。
- 每次資料修正都建立新的 `DATASET_VERSION_KEY`。
- QA 錯誤與核可結果綁定 dataset version。
- SWIP legacy 狀態可追溯到 review task。
- release candidate 只能採用 `ApprovedForRelease` dataset version。
- material table 只包含該 release 採用的 dataset version。
- material table 同一 release / report definition / business key 只能有一筆公開資料。
- 重複匯入必須在 review 或 release 前被偵測，且留下拒絕或取代的稽核紀錄。
- rollback 不會覆蓋歷史 material rows。
- 外部 read-only 查詢不會讀到尚未發布的 raw rows。

QA risk if not changed:

- 修正往返會覆蓋歷史，無法重現。
- 稽核通過資料與實際發布資料可能不一致。
- SQL view 可能讀到未發布或錯誤切換中的 raw data。
- `ACTIVE` 的語意在不同表冊不一致，無法作為發布控制。
- 2025-12-06 舊匯入與後續重匯若同時存在，可能被當成兩筆有效公開資料。

## 4. Duplicate Import Root Cause Review

已知問題不是單一表冊資料清理問題，而是生命週期缺少三個正式控制點：

- 資料身份：每張表冊版本需要宣告 business key，並把資料列轉成穩定 `BUSINESS_KEY_HASH`。
- 版本決策：同一 business key 再匯入時，必須明確判定為誤重複、修正版或允許多列情境。
- 發布防線：public material table 建置前必須拒絕同 release 內的 business key 重複。

三角色 review 結論：

| Role | Finding | Required correction |
| --- | --- | --- |
| System Architecture | 目前版本/發布邊界方向正確，但沒有 business key contract 就無法保證不重複。 | 新增 `ReportBusinessKeyDefinition`, `BUSINESS_KEY_HASH`, duplicate policy, release uniqueness gate。 |
| PO | 同年度重匯可能是錯誤重複，也可能是修正版；兩者都不能只靠最新時間或 `ACTIVE` 判斷。 | UI/流程需呈現 duplicate decision：reject duplicate 或 supersede previous dataset version。 |
| QA | QA 必須能重現 2025-12-06 舊匯入加上本次重匯的情境，並證明公開資料沒有兩筆。 | 測試需同時驗證 raw 可留歷史、review 可追溯、material table 只發布一筆 business key。 |

財 2-1、財 2-2、財 2-3 的第一階段 acceptance scenario：

```text
Given 2025-12-06 已存在 YEAR + YEAR_TYPE + DATA_SOURCE + UNIVERSITY_KEY 相同的資料
When 新 import batch 匯入相同 business key
Then raw table 可以保留兩次匯入歷史
And dataset version 必須標示 duplicate decision
And release candidate 若未處理重複不得發布
And public material table 同一 release 只能有一筆該 business key
```

## 5. Final Assessment

完整目標無法只靠現有表達成。

最低可行補強：

- 原 raw table 新增 import batch / dataset version / report definition version 欄位。
- 原 raw table 與 dataset row 新增 business key hash。
- 新增 report business key definition 與 duplicate policy。
- 新增 lifecycle tables。
- QA/SWIP/import error 加 nullable bridge key。
- 新增 duplicate detection 與 release uniqueness gate。
- 新增 release publisher 與 public material table。

完整目標需要破壞性變更：

- raw table lifecycle 欄位改 required。
- QA/SWIP 查詢全面 version-aware。
- 外部來源切到 material table。
- material table 套用 release/report definition/business key 唯一性約束。
- legacy SQL view 只能作為 compatibility view，不能直接讀 raw table 當公開 SSOT。
