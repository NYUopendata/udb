# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W12g（2026-11-05）：已完成IP_114_PRODUCTION行政1104單批資料修正與export-errors輸出。16720案拆為16724項結構化AI成果；移除RESULT四個JSON欄，RUN保存原快照路徑及SHA256、SCHEMA_VERSION=2、STATUS=Partial。243案人工成果整案優先，QCT與LOG標示REVIEW_COMPLETED；原分類／備註未改，QC不變、ATTEMPT仍0筆。高教588項（AI431／人工157）、技專388項（AI302／人工86），共976項；151個報表檔完成。

本輪資料與輸出已完成；通用v2執行器尚未完成。安裝中的current仍為舊版，不得依舊handoff直接啟動審查。W12d至W12f是歷史狀態，已由本次資料狀態取代。

W12h更正：本批全數已人工複審，243案採人工修正、16477案接受AI。待複審0；555項僅為AI當時建議。RUN.HUMAN_REVIEW_COMPLETED=1，確認時間代表本次聲明記錄。原分類、備註及976項Excel成果不變。

W12i（2026-11-09）：一覽表錯誤回報以SBR_IMPORT_ERROR為唯一位置並依行政覆核設定Y/N；補齊5張錯誤表，誤報改N，無法匯入只留internal；網路硬碟覆核後匯出已重新產生。匯入前人工調整改由`tools/ulist-normalize/compensate_ulist.py`處理。作業依[一覽表匯入流程](../../operations/ulist-import/README.md)，問題見[COE](../../../Docs/COE/2026-11-09-ulist-115-first-import.md)。

W12j（2026-12-01）：115/1一覽表第2次提供（second）兩邊已寫入正式庫，批次`hedb-115-1-second-20261130`、`tvedb-115-1-second-20261130`，維持ACTIVE=N、不通報、不寄信（U23）。校區身分改為學校＋校區名稱＋地址（U24，commit 474bac589），release `ulist-474bac5898f1`為現行`current`。115 first被併掉的校區已以修補腳本回補8列（高科大4、中華科大1、聖母1、馬偕2）。之後U25（轉碼）、U26（分機）、U27（備註「-」）與縣市代碼補救已進程式並回補正式庫，隔離重匯確認正式庫與新版一致（差異僅5041人工裁定、技專SBR首次檢出87筆待D10決定）。待辦：D10是否通報；本分支落後origin/master 5個commit，使用者2026-12-03決定暫不rebase。詳見[W12j](worklogs/W12j.md)。

## Next Recommended Actions

- 一覽表：決定「同校多個本部」是否通報；修校區基準查詢或固定明示`--baseline-year`；決定學校／校區／學院規則存廢、學系無任何學制歸屬、#337；改走補償後移除CLI自查公函發送地。詳見W12i與COE待辦。

- 已記錄[ULIST-QUALITY-01：姓名與專長品質問題漏記](../../../external/issues/ulist-name-expertise-quality-coverage-issue.md)。2026-11-06已修正校長／副校長與院聘教師正常候選的品質問題累加；狀態partially_implemented。剩代理人姓名、WRONG／拒絕來源涵蓋及資料庫／Excel端到端驗收。最新1441個單元測試案例通過，Release建置零警告錯誤；未部署、未回補既有批次，不影響本批人工已全數複審的結論。
- 維持本批輸出及備份，不直接重跑一次性repair.py。
- 使用者要求恢復時，先處理P0的三表契約與正式遷移，再處理人工功能與發布；以下是延期清單，不是本輪自動執行授權。
- P0｜v2執行器與三表契約：同步prepare/run/status/export/import-python讀寫，重新設計RUN、逐項RESULT與ATTEMPT關聯；已有v1案件ID不能當作新的逐項成果ID。使用者已擱置，未重新授權前不啟動。
- P0｜正式資料遷移與驗收：本次repair.py限16720案、243筆人工及空ATTEMPT，非通用migration。需支援非空ATTEMPT、既有人工FK、重入、版本偵測、回復及隔離SQL整合測試；不得重跑舊06-expertise-review.sql。
- P1｜人工複審功能：補正式寫入與完成狀態流程、逐欄回退、改碼對應及歷程。未來需求是人工完成且欄位非空才逐欄優先；此次243案整案優先僅適用應急資料，不得直接推廣。
- P1｜多次執行選取與證據管理：最後一次完成包含已結束Partial；本次RUN.FINISHED_AT採既有importedAt，不是模型完成時間。需補多RUN同時完成、原文變更、已失效人工結果的選取驗收，及檔案備份、搬移、保留期限與還原驗證。
- P1｜版本發布與文件收斂：修正版CLI僅在私有輸出目錄使用，未切換current、未commit/push。v1設計與操作文件仍須隨通用v2實作整體更新；發布前檢查worktree既有其他變更。
- 既有延期保留：網站／Windows驗收、正式全面切換與Python退役，以及報價、費用、用量管理、收據與額外演練仍未恢復。此次資料修正不代表完成這些工作。

## Guardrails / Decisions to Preserve

- 禁止對修正後資料庫執行舊v1 prepare/run/import-python及06-expertise-review.sql；v1 status/export也不保證可讀v2。
- 243案整案人工優先是本批特例；同碼118案、改碼125案，皆保留原人工文字。
- QC不變，不偽造歷史ATTEMPT，不呼叫付費API；最後完成包含已結束Partial。
- 保留worktree其他既有變更；本次未切換已安裝CLI、未commit或push。
- 本批空白人工欄位代表已複審並接受AI；未來新批次必須另有完成確認，不能由空白欄位推定。

## Unresolved Blockers

- 本批資料與Excel無未解阻礙；恢復通用AI執行前，v2 schema與v1 runtime不相容必須先解決。

## Open Questions

- 未來人工改碼如何識別被取代項目尚待功能設計；目前只有案件關聯及ERROR_ID，不能推測逐項對應。

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w12h-human-review-completion.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/administrative1104-data-repair.md`
- `tools/expertise-result-repair/repair.py`
- `tools/expertise-result-repair/effective.sql`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/SqlErrorReportQueryService.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/Sql/ErrorReports/ExpertiseEffectiveErrorList.sql`

## Command Refs

- `[]`
