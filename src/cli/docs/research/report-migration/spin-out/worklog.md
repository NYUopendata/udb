# Session Worklog

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Summary

研6category1全17來源migration完成離線交付；root依序審核Contract、骨架RED/Expected、Observed/GREEN、原始Excel獨立SQL驗收。正式schema/reference未驗證，尚待root scoped commit，未push。

## Completed Work

- Contract1.0.0保留全active legacy lookup、固定113補零、一主四從及deterministic id，主14/從9欄ERD trx_user修正明示。
- 骨架62案例61RED/1控制組；root修正5RED後專屬67GREEN，Expected與Contract鎖定bytes不改。
- Fresh Roslyn32types/7bindings/360calls/0semantic/0drift；全.NET1747PASS/1formalSKIP，Python383PASS/28subtests。
- 17實Excel每輪596來源列+371模擬補零，主967/從3868；JSON不寫DB，SQL雙輪不重設，從表CHECK回滾兩表及retry通過，最終2011/8041，7reference與原始SHA保持。
- root獨立oracle不import執行agent verifier，另直接查固定container全部列、7reference與142execution hashes一致。
- 只研6runtime/tests/tools及文件；共同Markdown僅append研6，YAML僅研6entry及root要求的top status／完成數精確修改，初始36其他dirty檔hash保持。

## Recent Commits

- `c7acb4ab4 docs: 排除研究類多餘的學術交流匯入`
- `c3c12e38a fix: 統一匯入端來源學校查詢並移除呈現狀態限制`
- `b9dafcb5e feat: 完成研5教師研究資助匯入與離線驗收`
- `13776dfb4 feat: 完成研4智慧財產權匯入與離線驗收`
- `682a5b886 docs: 更新研1收尾紀錄與下一張審查交接`
- `e8ceb3f74 feat: 完成研1計畫經費匯入與離線驗收`
- `00bbda94f feat: 遷移學生表冊 CLI 並整合共用查詢、正規化與隔離驗收流程 (#323)`
- `5721e8607 <feat>:(調整css路徑&更新單位)</feat> (#322)`
- `32a9d31da 新增一覽表截圖工具 (#321)`
- `0254b0ee1 <feat>:(更新jason)</feat> (#317)`

## Verification Summary

build collect/execute SUCCESS；fresh .NET full runner exit0=1747PASS/1formalSKIP，Python383PASS/28subtests。Gate4 runner exit0 receipt582ff3ec...；root獨立PASS_OFFLINE_ALL_17_PROFILES。git diff --check通過；尚未stage/hooks/commit，由root最後執行。

## Retained Issues / Follow-up

- 正式schema、identity/collation及正式完整cohort NOT_VERIFIED／formalReference NOT_RUN；SIM keys與100來源ID+sentinels只屬離線fixture。
- 固定113補零與同ID SQL未定tie-order保留legacy限制；研7未開始、研2／研3未決項不變。

## Governance Delta

根據root四gate收斂；先Contract/QA/RED再fill，Observed未覆寫Expected。明示兩audit欄trx_user、decimal15,2非零第三位拒絕及unknown school提前fail差異。Bootstrap case-only與fixture欄寬錯誤留失敗receipt，獨立空庫gate後只復原本輪03+90。

## Evidence Refs

- `src/cli/docs/research/report-migration/spin-out/root-contract-review.md`
- `src/cli/docs/research/report-migration/spin-out/root-expected-review.md`
- `src/cli/docs/research/report-migration/spin-out/root-implementation-review.md`
- `src/cli/docs/research/report-migration/spin-out/root-acceptance-review.md`
- `src/cli/docs/research/report-migration/spin-out/acceptance.md`
- `src/cli/.local/research6-replay-20261005/receipt.json`
- `src/cli/.local/research6-execution-lock-20261005.json`
- `/tmp/research6-corrected-full-green.log`
- `/tmp/research6-final-python-green.log`

## File Refs

- `src/cli/docs/research/report-migration/spin-out/contract.yaml`
- `src/cli/docs/research/report-migration/spin-out/expected-graph.json`
- `src/cli/docs/research/report-migration/spin-out/observed-graph-corrected.json`
- `src/cli/src/IPWeb.AccountingImport.Cli/Research/SpinOutStages.cs`
- `src/cli/tools/acceptance/research_spin_out_acceptance.py`

## Command Refs

- `build collect -> execute --catalog /tmp/research6-build-catalog.json --target research6`
- `test run --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx`
- `PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages /home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python -q`
- `research_spin_out_acceptance.py render / normalize / replay (see usage.md for exact arguments)`
