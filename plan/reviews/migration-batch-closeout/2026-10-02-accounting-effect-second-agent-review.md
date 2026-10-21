# Accounting EF01 獨立審查

範圍：十個 ApplyBusinessRules 的 Pure → Effect 宣告、contract 1.2.2、架構測試及 identity verifier。Base：`00bbda94f3c83bd6f77f4770cbfe08fec296f20f`。

Reviewer：`accounting_effect_review`。Production／contract 無阻擋項。發現 verifier 使用 assert 在 Python optimized 模式會失效；已以非 assert 的 `if not __debug__` 拒絕該模式，普通模式再驗成功，`python3 -O ... --help` 明確拒絕。

## 等價證據

- 十個 production 檔案還原單一 annotation 後與 base 全文位元一致；SQL、篩選、轉換、寫入與例外未更動。
- Fresh Roslyn：0 semantic errors，70 accounting bindings 與 calls 不變，10 executor Definition 不變。
- CLI／Domain 無 custom-attribute reflection consumer；AccountingSeedStageExecution 直接呼叫 delegate。
- 獨立 PE metadata 檢查實際 Infrastructure.Seed 3.2.0 DLL：無 Contracts assembly reference、Governance／StageAttribute type reference、custom attribute reader member reference。不是套件完整反編譯證明；其他功能存在 GetMethod／Invoke，不將粗略 callsite 掃描視為完整 IL 證明。
- Red：98 pass、10 expected fail。Green solution：1621 pass、0 fail、1 skipped（正式資料庫連線測試）。Build skill SUCCESS，0 diagnostics。測試專案既有 warning 不宣稱清零。
- 真實來源／正式 DB 重播未執行；豁免僅限此 metadata-only 批次，不涵蓋後續 Shape／SQL 重構。

## 重現入口

原始 before graph：`/tmp/udb-accounting-architecture-fucdzY/graph.json`；after graph：`/tmp/udb-accounting-ef01-after.json`。圖雜湊與各檔雜湊保存在 `src/cli/docs/accounting/stage-role-refactor-2026-10-02/effect-identity.json`。暫存檔不是永久存證；重建 before 時應在 base checkout 使用相同 scanner 與實際 MSBuild inputs。

```sh
python3 src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/collect.py /home/cys/core/projects/udb /tmp/udb-accounting-ef01-inputs
dotnet run --no-restore --project src/cli/docs/shared-cli-runtime/roslyn-architecture-audit-2026-10-01/reproduce/execution-roslyn/ExecutionScanner.csproj -- /home/cys/core/projects/udb /tmp/udb-accounting-ef01-inputs /tmp/udb-accounting-ef01-after.json
python3 plan/reviews/migration-batch-closeout/2026-10-02-accounting-effect-verify.py --repo /home/cys/core/projects/udb --before /tmp/udb-accounting-architecture-fucdzY/graph.json --after /tmp/udb-accounting-ef01-after.json --output src/cli/docs/accounting/stage-role-refactor-2026-10-02/effect-identity.json
dotnet test src/cli/IPWeb.AccountingImport.slnx
```

Reviewer 已複查 optimized 模式拒絕與乾淨樹相容性修正，最終判定 EF01 無剩餘阻擋項。完整測試由主 agent 確認。整體 role/helper 審查尚未完成；SH01／HP01／QL01／MT01／DOC01 保持待辦。既有未提交學生與 migration 文件修正排除於本批提交。
