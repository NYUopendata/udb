# FinancialSituation 既有更新路徑 LOG 日期長度錯誤

狀態：日期投影、schema enforcement與MT01均已修復並驗證。下文保留原始角色批次範圍與失敗調查，最新結果見末節。

## 範圍與證據

SH01 財2-9 前置驗收使用未修改的 before DLL，W2 113／114與W4私校來源首輪插入成功，第二輪更新均失敗於 LOG 第15欄長度。來源與隔離庫結果見 `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/acceptance-facts.json`。正式資料庫未連線或修改。

已查明 documented ERD 的 TRX_DATE 為 varchar(19)。QueryService 對該字串套用日期格式轉換後再串接一次前8字，導致19字元日期變成28字元。LOG builder沿用此字串，bulk copy無法寫入varchar(19)。這是既有查詢投影與schema不符，並非本次stage重構引入。

本機 SELECT 診斷：stored_length=19、projected_length=28。原值日期及完整診斷保留 `.local/accounting-sh01-financial-situation/trx-date-diagnostic.json`。失敗前後main、log與sequence完整state相同；不代表混合insert/update所有失敗模式已驗證。

## 決策與處置

使用者裁定保留現行行為、只重整Rules／Shape，本批不修改QueryService、persistence adapter或schema enforcement。記錄scope escalation，不將原失敗改標為PASS。SH01角色重構可單獨審查，FinancialSituation完整SOP及SH01總體sign-off仍未完成。

後續由accounting persistence maintainer先修訂日期投影契約與測試計畫，新增真實SQL的varchar日期red、再修復投影；同步評估DataTable長度／可空約束與MT01 late materialization。必須重跑三來源兩輪成功更新、main/log全欄snapshot、numeric sums、serial/key/sequence及混合交易rollback後才關閉。

## 預防與限制

驗收必須用target documented schema，避免測試替身中的日期型別掩蓋字串投影錯誤。unit green與首輪insert成功不能取代update驗收。停止以相同before重試期待不同結果；after只用於確認角色重構沒有改变此失敗與rollback行為。

## 日期修正結果

使用者另行核准原值投影後，persistence contract2.0.1先定義varchar日期逐字保存，再以真實SQL測試重現19→28的red。QueryService僅改為TRX_DATE原值，無schema或predicate變更。三來源date-fix phase各自兩輪成功，LOG22／21／100筆與各來源更新前main全欄相同，serial增加、key與SEQ不變；JSON仍與before一致。原before/after失敗artifact未覆寫。

證據：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/date-fix-facts.json`；review：`plan/reviews/migration-batch-closeout/2026-10-02-financial-date-review.md`。日期問題不再阻擋，但MT01混合insert/update與schema enforcement須另驗，不以此次source replay通過標整體完成。

## Schema／MT01 後續關閉

persistence2.1.0已將insert／LOG／update全部materialize與驗證前移至第一個bulk之前。6項compiled red後green；真SQL混合1新增＋2更新檢查，以及第二筆更新失敗時main／LOG／SEQ全狀態rollback通過。三來源再次兩輪真正提交成功。證據：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/materialization-facts.json`。舊WinForms僅先組單一insert表再bulk，沒有新增CLI的mixed update／LOG路徑；但舊DataTable本身也無length/nullability約束，不能稱舊版已有完整schema防護。保留ACTIVE=N與school-group upsert，不恢復舊insert-only行為。
