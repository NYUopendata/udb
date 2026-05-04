# OpenData Release Lifecycle Review Assessment

Document metadata:
- Version: 0.1.0
- Status: draft
- Last updated: 2026-05-04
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
- rollback 不會覆蓋歷史 material rows。
- 外部 read-only 查詢不會讀到尚未發布的 raw rows。

QA risk if not changed:

- 修正往返會覆蓋歷史，無法重現。
- 稽核通過資料與實際發布資料可能不一致。
- SQL view 可能讀到未發布或錯誤切換中的 raw data。
- `ACTIVE` 的語意在不同表冊不一致，無法作為發布控制。

## 4. Final Assessment

完整目標無法只靠現有表達成。

最低可行補強：

- 原 raw table 新增 import batch / dataset version / report definition version 欄位。
- 新增 lifecycle tables。
- QA/SWIP/import error 加 nullable bridge key。
- 新增 release publisher 與 public material table。

完整目標需要破壞性變更：

- raw table lifecycle 欄位改 required。
- QA/SWIP 查詢全面 version-aware。
- 外部來源切到 material table。
- legacy SQL view 只能作為 compatibility view，不能直接讀 raw table 當公開 SSOT。
