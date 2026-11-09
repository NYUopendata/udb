# 教20-1 目前狀態與交接

2026-11-04 最新裁定：使用者要求系名直接寫入，撤銷必須使用 nvarchar 的限制；文字 NULL 轉空。當期高教來源改依[直接寫入契約](../teacher-direct-storage-20261104.md)處理，驗收與補匯見[當期紀錄](../teacher-direct-storage-acceptance-20261104.md)。以下保留 11410 舊批次歷史，不能再把 Unicode schema 遷移當作當期匯入前提；舊批次及衍生 view 未因此重跑。

2026-11-02：**114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING**。本文件為依共用 migration SOP 收尾後的目前入口；10月13日 blocked 文件保留歷史，不代表目前仍等待字形裁定。本批實作與證據一併提交，提交識別見本文件的 git log 與最終回報。

使用者已裁定「保持原字」：系名只 trim 頭尾，Unicode碼點不變。CLI 在持久化交易最前面檢查目標必須為 `nvarchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS`；不相容時整批拒絕，不自行改 schema 或修既存資料。公開 JSON／mssql 成功報告的 `excludedRows` 保存四個助教原列與原因，MOE為空陣列。

## 已完成與證據入口

- [契約](contract-candidate.md)、[決策](decision-record.md)、[Unicode設計變更](unicode-design-change-20261102.md)及[排除追溯補充](exclusion-report-change-20261102.md)：保留原字、嚴格群鍵、既存保護與報告責任。
- [Unicode有效RED](unicode-red-record-20261102.md)與[GREEN](unicode-green-record-20261102.md)：同測試20案；新schema負例確實在任何bulk前拒絕，含0新增情境。教20全部70案及架構37案通過。
- [排除清單有效RED](exclusion-red-record-20261102.md)與[GREEN證據](evidence/exclusion-green-20261102/summary.json)：兩份真公開CLI JSON以獨立原件核對。
- [本機隔離驗收](gate4-unicode-acceptance-20261102.md)：14,201群／56,804原因；EMPTY與SNAPSHOT各連續兩輪，第二輪0新增且資料hash不變。SNAPSHOT原56,792列全14欄保全，新增72列N，最終56,864列；來源原字八列與既存舊字八列在真unique index下並存。拒絕、真bulk回滾及同庫不reset重試通過。
- [Gate5收尾](gate5-closeout.md)：完整solution build成功，.NET 2,194通過／0失敗／2既有環境未執行，相關Python 3通過。[主agent逐關複核](parent-review-20261102.md)另存。

## 正式與衍生範圍

正式庫本輪只有SELECT，DDL、DML、正式匯入與發布均為0。正式系名仍為varchar，CLI會拒絕；[正式schema草案](formal-unicode-schema-plan.md)僅文件，須另案處理schema、依賴view metadata及下游支援。既存八個字形列不更正；0007舊鍵及1085原資料亦保全。

教20-2共用raw已有本輪證據，但完整view相依join與全欄輸出仍 **NOT_RUN**。本輪只驗raw的ACTIVE／嚴格字形投影；新增72列皆N，不代表可直接發布。教21位於另一worktree／分支，尚未整合至本分支，不將其48筆修復策略套到教20。

## 重播與資料保存

完整正式唯讀快照、正規化檔、CLI JSON／CSV與逐原列ledger保存在本worktree的 `src/cli/.local/teacher20-unicode-20261102/`，不只依賴暫存目錄。repo保存摘要、hash與可審查腳本；包含原列的排除RED原始輸出留本機，repo副本明確標為redacted。

目前入口為 `oracle/unicode_acceptance.py` 及[Gate4所列腳本](gate4-unicode-acceptance-20261102.md#證據歷史與重播)。只允許本機 `127.0.0.1:14352` 固定八庫，bootstrap拒絕重用庫，驗收鏈不可reset。歷史 `bootstrap_gate4_isolated.py` 會重新連正式取得資料，不能當成離線重播入口。SQL varchar讀取採Unicode文字投影；舊driver摘要與新投影摘要透過唯讀checkpoint連接，不可混為同一hash格式。
