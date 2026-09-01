# 2026-07 校務評鑑匯入作業經驗

## Metadata

- item_type: `lessons-learned`
- status: `draft`
- owner: `OpenData`
- source_chain:
  - [`IE-20260713-14-OPERATION` 證據](../evidence/institutional-evaluation/2026-07-13-14-institutional-evaluation-operation/README.md)
  - [`校務評鑑匯入 Workflow`](../operations/institutional-evaluation-import/README.md)
  - [`校務評鑑認可結果稽核規格`](../design/specs/institutional-evaluation-audit/README.md)

## 結論

本次匯入功能最終可完成 20 筆寫入，但證據、交易、重覆資料、報表 View 與 audit log 是在寫入後才逐步補查。2026-08 的後續驗收又確認一般測試與 JSON 仍不足以證明 SQL Server 實體路徑。未來作業必須先建立證據目錄，依「來源確認 → schema／重覆／稽核預檢 → JSON 預寫入 → Docker Test MSSQL 兩輪實寫／rollback／清場 → production 人工核准 → 正式 MSSQL 寫入 → 新連線驗證 → 發布／修正 → 證據封存」的順序執行。

## 經驗與固定改進規則

| 觀察 | 影響 | 後續固定規則 |
| --- | --- | --- |
| JSON 預寫入仍需透過 `UniversityQueryService` 查學校鍵值 | 沒有資料庫連線時，dry-run 也無法完成 | 將「無資料庫副作用」與「完全離線」分開描述；執行前驗證查詢連線，但不得開啟寫入權限 |
| 實體 SQL Server schema 採區分大小寫的欄位名稱，ERD 與實體名稱曾不一致 | BulkCopy 在提交前失敗 | 每批先讀取 `INFORMATION_SCHEMA.COLUMNS` 並保存 schema fingerprint；DataTable／BulkCopy mapping 必須逐字相符 |
| JSON 產物與 build log 寫在 `/tmp` | 重建時原始 artifact 已消失 | 所有可追溯輸出從第一步即寫入 `core/evidence/<domain>/<evidence-id>/`；`/tmp` 只能放可拋棄中間檔 |
| 第一個交易曾在同連線回報提交，但新連線仍看到舊值 | 單一連線的成功訊息不足以證明持久化 | 寫入前確認 autocommit／明確交易模式；提交前檢查 `@@TRANCOUNT`；提交後必須以新連線重查 |
| 重覆資料在新批次啟用後才發現 | 造成後續停用與額外人工判斷 | 重覆比對必須在 MSSQL 寫入前與啟用前各執行一次，鍵值至少包含週期、來源、學校與項目 |
| 以日期猜測舊批次曾指向錯誤資料 | 可能停用另一組無重覆學校 | 日期只能協助縮小範圍；最終目標必須由業務鍵與保留批次 join 推導，並核對逐筆清單 |
| 報表 View 沒有篩選 `ACTIVE=Y` | 聚合函式選到過時備註 | 發布前驗證 View 定義與輸出分布；資料停用不能取代 View 的有效狀態篩選 |
| 主表雖有 log 表，但沒有 trigger；直接更新未寫 audit | 20 筆停用缺少異動前快照 | 所有主資料異動必須在同一交易先寫 log 再更新；補登必須標為 `Backfill`，不得偽裝成即時稽核 |
| PR 描述記載「已驗證」，但沒有附件、CI run 或持久化 receipt | GitHub 敘述無法單獨支持稽核 | PR 只引用 `core/evidence` 的 evidence ID；執行輸出、查核結果與核准紀錄必須先落地 |
| CLI 未將唯一批次識別寫入目標資料 | 只能以 `RPT_SEQ` 範圍與時間推回批次 | 每次作業先建立 evidence ID 並在證據中綁定來源雜湊、Git SHA、序號範圍及人工核准；是否增加持久化 batch ID 尚待另案決定 |

## 已納入 Workflow 的控制點

- 固定的人員／Agent 閱讀順序與啟動回報格式。
- 寫入前建立 evidence manifest，先保存來源雜湊與 Git 狀態。
- JSON、Docker Test MSSQL、production MSSQL、啟用、停用與 View 變更分成不同 gate。
- 寫入前 schema、重覆、log／trigger、View 定義均須預檢。
- 所有資料異動要求明確交易、audit 一對一與新連線驗證。
- 未完成的證據只能標示 `partial`、`reconstructed` 或 `尚待確認`，不得宣稱完成驗收。

## 尚待決定

- 來源 Excel／PDF 是否納入 Git LFS、外部文件庫或其他受控儲存；目前本機 `external/import/` 仍是未追蹤資料。
- 資料庫 View DDL 的正式版本化位置與部署流程。
- 是否在資料表或 import contract 增加持久化 batch ID／source hash。
- 2026-07-14 漏記 audit 的 20 筆是否核准執行 Backfill。
