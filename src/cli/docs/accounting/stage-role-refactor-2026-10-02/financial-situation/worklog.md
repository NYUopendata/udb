# Session Worklog

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Summary

FinancialSituation schema與MT01修正完成，commit 50561b4eeb4d50964fed1ee3a464ffa19891ae63。SH01五張均驗收通過、MT01關閉；會計整體架構仍未完成。

## Completed Work

- 主表17欄與LOG18欄明訂length／nullable，AUDIT_RANGE model不可空
- insert／oldLOG／newUpdate全部materialize與驗證後才第一個bulk，原serial WHERE保留
- 真SQL混合1新增＋2更新於Commit邊界驗證，以及第二筆更新故障全交易回滾
- 三來源重新兩輪真正提交，保留原before／after／date-fix artifact；board、COE與acceptance同步

## Recent Commits

- `50561b4ee fix: 補齊財務查核欄位約束與混合寫入交易驗證`
- `5a6a1592b docs: 更新財務查核日期修正的提交交接`
- `b081af93e fix: 保留財務查核日期原值以修復更新日誌溢位`
- `3369b247e docs: 補齊財務查核角色重構與驗收阻擋交接`
- `f62516d31 refactor: 重整財務查核 Rules 與 Shape 並保留既有更新行為`
- `a239d45fd docs: 補齊私校資本支出驗收的提交交接紀錄`
- `95e692ac7 refactor: 重整私校資本支出階段並修正重複匯入配號`
- `bd19bf131 docs: 補齊私校經常支出驗收的提交交接紀錄`
- `ad5b7a065 refactor: 重整私校經常支出階段並修正配號與捨入`
- `48ff43153 docs: 補齊私校收入驗收的提交交接紀錄`

## Verification Summary

6項compiled red後green；完整.NET1722 passed／0 failed／9 skipped，Python245 passed。D01／M04／M05真SQL實跑，第二次更新故障後main／LOG／SEQ全回滾。三來源兩輪durable提交22／21／100，完整LOG舊值、serial+1、key／SEQ不變、JSON等價。build零diagnostics，fresh Roslyn零diagnostics、266 bindings不變；獨立contract／架構／QA／code／七維效益PASS。

## Retained Issues / Follow-up

- HP01私有parser、QL01選項、DOC01歷史文件待辦；整體architecture NOT_COMPLETE
- 既有serial＋shared allocator Int32容量另批契約與邊界測試
- SQL varchar byte容量由SQL最終強制，DataColumn字元上限不代表全部編碼bytes
- M04在真SQL Commit邊界核對後rollback fixture，非durable mixed提交；來源重播另驗durable提交
- 不push、正式庫零存取、保留其他dirty

## Governance Delta

persistence2.1.0，contract-first／compiled-red／fresh架構gate先於完整green與來源重播。test與migration-batch-closeout維持證據及獨立審查，coding產生同lineage交接；依使用者每批完整SOP要求啟用handoff，不修改git facts。

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/financial-situation/materialization-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-financial-materialization-review.md`
- `Docs/COE/2026-10-02-financial-situation-existing-log-date-overflow.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/financial-mt-green-plan.json`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase materialization --reset`
