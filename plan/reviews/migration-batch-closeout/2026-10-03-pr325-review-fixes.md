# PR 325 review 修正

## 範圍與預期

- r4171711428：Financial 永久驗收器的 IS_OLD NULL／非 Y predicate、DISTINCT code/key/name 對齊 DapperUniversityQueryService；不修改 runtime。
- r4171711417：LocalSqlDatabase 固定 Chinese_Taiwan_Stroke_CI_AS，沿既有 accounting-test-db contract；不變更伺服器或正式資料庫設定。
- r4171711440：COE 索引改為離線修復完成，保留正式 metadata 未核實限制。
- 保留全部既有學生／report／AGENTS 等 dirty，不代為提交。

## QA 與獨立 review prompt

請檢查上述三項與 runtime／accounting-test-db 契約等價，優先列 findings；核對同 key 異名仍拒絕、完全重複列可合併、NULL／N／X／空字串及 old／inactive／noncurrent 篩選。
Python 永久測試以 SQLite 執行實際 predicate／DISTINCT，只替換固定四碼 fixture 的 SQL Server ID 格式 expression 及 dbo prefix；此測試不聲稱驗證 SQL Server collation。
真實 SQL 永久測試查 database／column collation 與中文 varchar round-trip；完整 SQL suites 覆蓋欄位約束及混合交易回滾。
提交前僅 stage 本批工具、測試、契約、COE 索引及證據；worklog／handoff 使用 coding 同 lineage 更新。

## Red

- `/tmp/pr325-python-red/events/root/2026-10-03/events.json`：4 failed、5 passed，NULL／X／空字串及完全重複列重現缺陷。
- `/tmp/pr325-dotnet-red/events/root/2026-10-03/events.json`：新增 collation 測試失敗，實值 SQL_Latin1_General_CP1_CI_AS，預期 Chinese_Taiwan_Stroke_CI_AS。

## Green 與限制

- Contract／QA independent review PASS 後實作。完整 .NET 1880 passed／0 failed／1 formal lookup skipped，Python 377 passed。計數包含既有 dirty 測試，不冒稱乾淨 checkout 相同計數。
- Build PASS：`/tmp/build-log-bw14jkqa.json`；首次呼叫多帶 `--` 導致 MSB1001，改為 skill 的 `--no-restore` 參數後通過，非程式編譯失敗。
- `pr325-review` 新 phase：兩模式各 13 來源首次／再次 SQL 與 JSON 通過；Financial 12 次 standalone 通過、shared Web 150 列及原始來源 hash 不變。
- Facts：`src/cli/docs/accounting/stage-role-refactor-2026-10-02/pr325-review-facts.json`。Runtime 未修改，正式 metadata 與 DOMAIN_DECISION 限制保留。
- `git diff --cached --check` 提交前檢查；core.hooksPath 未設定且預設 pre-commit 不存在。

## Final review

related_ratio_sop_review：PASS。11 staged 檔無 runtime 或既有 dirty 混入，cached check 通過；三 finding 均已修正，原始測試 events、build 與兩模式 raw facts SHA 及來源結果已獨立核對。SQLite 範圍、dirty 計數與正式 metadata 限制均保留，無新增阻擋。
