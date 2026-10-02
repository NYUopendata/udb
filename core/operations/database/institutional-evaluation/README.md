# 校務評鑑認可結果資料庫作業

本目錄保存可執行的資料庫作業資產；業務規則的正式來源為
[`../../../design/specs/institutional-evaluation-audit/README.md`](../../../design/specs/institutional-evaluation-audit/README.md)。

| 檔案 | 用途 | 執行狀態 |
| --- | --- | --- |
| `20260714_sird_institutional_evaluation_activate.sql` | 建立具原子稽核能力的啟用預存程序 | 建立／更新定義，不直接更新資料 |
| `20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql` | 補登 2026-07-14 已完成之 20 筆停用的異動前快照 | 僅供核准後執行 |
| `20260831_sird_institutional_evaluation_replace_active_batch.sql` | 建立新列啟用與舊列停用皆具原子稽核的替換預存程序 | 2026-09-01 已依 G3／G4 核准持久部署並提交 100／100／200 替換；新連線驗證通過 |
| `20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql` | TVEDB 第二週期 View 只投影 `ACTIVE='Y'` | 2026-08-31 已先 rollback 預演，再部署至 production 並以新連線驗證仍為原 73 列 |

## 作業邊界

- 所有寫入均須由呼叫端顯式開啟交易，檢查輸出後才可提交。
- 正常異動使用 `Update` 稽核類型；歷史漏記僅能使用 `Backfill` 稽核類型。
- 本目錄保存本作業群組新增的可執行 SQL；`core/design/specs/` 不放 SQL 語法。既有 `Docs/DatabasePatches/` 資產不受此敘述影響。
- 本作業專屬 View DDL 與替換程序共同保存在本目錄；跨領域共用 View 是否另移至 `core/operations/database/views/` 仍尚待確認。
- 替換程序以新批次連續 `RPT_SEQ` 識別新列，但以完整業務鍵配對舊列；每替換 `N` 個業務鍵，必須同時產生 `2N` 筆主表異動與 `2N` 筆異動前 audit。
- 本次 View 修正的正式資產為 `20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql`；部署事實只能由本批 evidence 的 rollback 與 post-commit receipt 證明，不能只依檔案存在推定。
- G1 只允許在可拋棄的 `accounting-import-mssql` 測試容器部署此定義並執行 `ROLLBACK` 預演；不得因此推定正式環境已部署或取得 G2–G4 授權。
- 2026-09-01 production preview 已將本定義與 100 筆新啟用、100 筆舊停用及 200 筆 audit 放在同一明示交易驗證後完整回滾；新連線確認資料、log、View 與 SP 均回復。此 receipt 不等於正式 G3／G4 commit 授權。
- 使用者其後以「正式切換」明確核准 G3／G4。正式交易於 2026-09-01 09:21:05（Asia/Taipei）提交，PatchId 為 `IE-20260831-1150626-C2-REPLACE-001`；新版 100 筆有效、舊版 100 筆失效、200 筆 audit 與 73 列 View 均經新連線驗證。
- SQL Server 會正規化 stored module 的 `CREATE OR ALTER PROCEDURE` header。部署驗證須同時保留 raw definition hash，並只允許此 header 差異的 canonical 比對；其他差異一律停止。

## 參考來源

- [校務評鑑認可結果匯入與發布 Workflow](../../institutional-evaluation-import/README.md)：完整 gate、執行順序與證據要求。
- [校務評鑑認可結果稽核規格](../../../design/specs/institutional-evaluation-audit/README.md)：業務規則正式來源。
- [`IE-20260713-14-OPERATION` 重建證據](../../../evidence/institutional-evaluation/2026-07-13-14-institutional-evaluation-operation/README.md)：既有匯入、啟用、停用、View 修正與 audit 缺口的事後重建證據。
- [啟用預存程序](20260714_sird_institutional_evaluation_activate.sql)：本作業的資料庫定義資產。
- [停用稽核補登作業](20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql)：本作業的補登資產。
- [原子替換預存程序](20260831_sird_institutional_evaluation_replace_active_batch.sql)：已核准、持久部署並用於本次 production 原子替換；後續批次仍須使用新的唯一 PatchId 及獨立 gate。
- [TVEDB 第二週期 View 有效列篩選](20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql)：已受核准部署的正式 DDL；執行證據見本次 evidence。
- [`IE-20260831-1150626-TVEDB-CYCLE2-01`](../../../evidence/institutional-evaluation/IE-20260831-1150626-TVEDB-CYCLE2-01/README.md)：本次 100 筆差異批次與 View 候選證據。
- [既有資料庫修補作業](../../../../Docs/DatabasePatches/20260113_sird_institutional_evaluation_cycle3_fix.sql)：既有可執行 SQL 資產位置之佐證。
