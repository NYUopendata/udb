# 教13 Gate 3 Observed Graph

狀態：Gate 3 實作完成，待主 agent 審查；隔離 SQL 資料驗收屬 Gate 4。對照 [鎖定 Expected Graph](expected-graph.md)。正式 `HEIP_114_PRODUCTION` 僅作參照 SELECT，寫入 0。

```mermaid
flowchart TD
  A[技職司 114 列 + 高教司 84 列] --> N[兩份 mapping + 共用 Python]
  N --> F[兩份 normalized XLSX + manifest + report]
  F --> C[CLI teacher-part-time-hourly-fare import]
  C --> V[Validate: 原件/設定/產物/報告 SHA、sheet、11 欄、198 原列]
  V --> B[ApplyBusinessRules: 114 上期間、現行校碼、日夜/旗標/日期/薪額]
  B --> S[ShapeTarget: 198 來源列展開四職級共 792 列]
  S --> K[來源自然鍵查重]
  K --> J{target}
  J --> Q[JSON preview: 792 ready、零寫入]
  J --> P[SQL 單交易: 鎖表查既存業務鍵、同值忽略、異值/重鍵拒絕]
  P --> I[SEQ_RPT 配號 + 缺鍵 bulk insert + commit 或 rollback]
  Q --> R[ProjectResult: 原列、11 格、職級列命運]
  I --> R
```

| Expected 節點 | Observed 與界線 |
| --- | --- |
| Python | 兩來源 114＋84 列，原件 2,178 格獨立預核零差；來源、產物、報告與 mapping SHA 及原列對應在 Gate 2 證據。 |
| Validate | CLI 從 normalized XLSX、manifest、report、config 讀取；驗四種 SHA、來源路徑、sheet、11 欄、列數與 2–115／2–85 原列映射。CLI 不重新解析原始 Excel。 |
| ApplyBusinessRules | 現行 `SYS_RPT_MST` 期間鍵 `00002090C5F2`；按校碼查現行唯一校鍵。學校名稱保留在 11 格原值，來源 SHA 鎖定；**沒有宣稱與現行校名全數相同**。唯讀比較 100 校有 96 校同名、4 校不同名：1065、1085、1292、1R08，詳見 `evidence/gate3-school-name-compare.json`。因來源名稱含財團法人全稱差異，校名不作校鍵選擇或拒絕條件。 |
| 日期 | 移除第一個 `(` 起的說明，再驗日期與西元年，西元年減 1911；月日字面位數保留，結果限制 `varchar(10)`。核定原件只有 10 種日期原字串，原先單一完整括號 regex 對這 10 種全數等價；最終實作與新增行為測試涵蓋連續括號說明。 |
| ShapeTarget | 技職 `-` 保留、高教「是／否」映成 `Y/N`；每來源列固定四職級。真 CLI JSON 預覽 198→792，TVEDB 456、HEDB 336，每職級 198，792 列全 `ready`，零寫入。 |
| PrepareWrite | SQL 交易內以五欄自然鍵查既存；同值忽略、異值整批拒絕。既存同業務鍵多列時明確整批拒絕，理由定位來源列，配號與插入均不執行；此政策在單元測試驗證。JSON 預覽不查既存，不能推論正式庫重匯結果。 |
| Commit | 新列 `ACTIVE=N`，忽略既存列不更新；例外返回 `rolled_back`、context Dispose 回滾。真隔離 SQL insert／故障／重試與逐欄對帳尚待 Gate 4。 |
| ProjectResult | JSON 逐職級列含來源單位、原列號、原 11 格、目標欄與狀態；來源錯值以 `issues` 保留原列。 |

Gate 3 最終目標測試 24／24、全套 unit 1,549／1,549、architecture 37／37。真 CLI `--target json` 預覽 exit 0；摘要在 `evidence/gate3-final-preview-summary.json`，含原格與薪額的完整 `evidence/gate3-final-preview.stdout.json` 僅留本機並由局部 `.gitignore` 忽略，SHA 在 `evidence/gate3-artifact-hashes.json`。連線以單次子程序環境從本機 `ImportExcel/App.config` 讀參照設定，增加 `Encrypt=False;TrustServerCertificate=True` 後完成唯讀查詢；先前 TLS pre-login 失敗的 exit 與輸出保留，程式及設定檔未改。測試 TRX 同樣留本機，雜湊納入證據。

Gate 2 RED 的 21 案在同一 source snapshot 真失敗；Gate 3 新增的第一個括號與既存重鍵案例屬後續補強，未追溯宣稱為原始 RED。先前為符合正式 `varchar(12)` 而修正兩個合成測試的校鍵長度，僅修正 fixture，未改鎖定需求。
