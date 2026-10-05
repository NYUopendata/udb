# 研6交付複核

Reviewer為root（本輪第二agent），不另派subagent。從行為回歸、legacy等價、來源/schema與雙表交易證據複核本研6category1批次。

範圍清單見 `src/cli/docs/research/report-migration/spin-out/delivery-files.json`，只有本輪檔案與共同dirty文件中的研6delta；尚未stage。對照Legacy／migration mapping為同目錄 `2026-10-05-research6-mapping.md`。

既有獨立審查：spin-out/root-contract-review.md、root-expected-review.md、root-implementation-review.md、root-acceptance-review.md。Contract SHA a78c0318...與Expected70ce5277...保持；Observed32/7/360/0，.NET1747PASS/1formalSKIP、Python383PASS/28subtests。實際17來源原596列/round加模擬補零371，主967/從3868兩輪與child CHECK rollback/retry，最終2011/8041；原資料與7refs全欄不變。

請確認：

1. Findings依嚴重度及source path/line列出；若無新增findings，明示已核證據與正式未驗限制。
2. shared YAML僅研6entry、Markdown三份只append，研2／研3成果與舊共同lineage未帶入本批stage。
3. SQL不可把模擬cohort/identity/collation說成正式權威；trx_user、precision拒絕與transaction等明示差異在Contract及mapping保留。
4. root階段執行 `git diff --cached --check`、repository hook與scoped commit；本subagent沒有stage。不得push。

root四gate結果已保存於上述review檔案；本prompt承接最後commit範圍複核，不重設DB或重播已完成庫。
