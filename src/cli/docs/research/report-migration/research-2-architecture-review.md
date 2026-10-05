# 研2 pure verifier — 實作審查包

## 歷史切片：pure 階段

以下至「目前架構」前內容只記錄當時pure-only審查，278 tests及尚無adapter/setup是歷史狀態，不是最新全slice signoff。

狀態：ROOT_PURE_REVIEW_PASS_WITH_DECLARED_LIMITS，非表冊驗收完成。Root已全文對照pure工具/原view CTE/三UNION/division/MTL，在聲明ASCII CI與數值域無新阻擋finding；獨立重跑33PASS（`/tmp/research-2-root-pure-green`，runner0）。原23案及追加10案RED均已核准才fill；view／importer／provider完全未改。

`tools/acceptance/research_derived_acceptance.py`責任邊界：

- `_cooperative_groups`：raw → university與combo join → 三A桶聚合，保留join multiplicity與ACTIVE。
- `_teacher_groups`：三來源獨立聚合後串接，不加年度range；第三來源先DISTINCT period，保留semester/ACTIVE分組。
- `characterize`：純snapshot → 15欄projection，按year/school join，再MTL left join；不查DB、不寫source、不改傳入snapshot。
- `sql_mean`：Decimal運算／SQL限定precision／round-half-away與overflow；零分母保留error。
- `compare_rows`：完整dictionary的multiset差異，保留missing/extra欄、null和duplicate counts；不把school-year當唯一key吞重複。

當時尚無DBadapter或bundle生成器實作；工具不importnormalizer或生產view結果。這不是第二個匯入CLI，也沒有七階段runtime需要新增Roslyn binding；後續.NET CLI仍沿研1已審實作。

驗證：`/tmp/research-2-pure-green.xml` 33 passed；`test` skill完整Python suite `/tmp/research-2-full-python.log` **278 passed**、0failed。新增acceptance工具使layout inventory由22→23，其餘分類界線未改。

已明列限制：ASCII CI token/U+0020尾空白限定，非完整Chinese collation；decimal38 SUM及SQLoptimizer錯誤順序未characterize；source metadata四校版本差異未解；formal reference NOT_RUN。Pythongreen不代替真SQL/view全15欄或112來源完整驗收。

## 目前架構：reader / setup / task 分離

- `research_derived_acceptance.py` 保留pure functions，另有DerivedReader固定SELECT＋loopback/expectedDB guard、Decimal文字讀取；checked_rows/teacher_totals/raw_expected皆唯讀。沒有artifact寫入、沒有新增生產writer。
- `acceptance_db/research_derived_bootstrap.py` 僅setup：先核六SQL SHA，再在記憶體組完整ERD/view/teacher fixture/classification overlay及manifest，最後寫generated artifacts；不execute SQL。R15原先放readonly工具的候選被root拒絕並保留superseded RED，新獨立模組重做真RED後才fill。
- `.local/research-2-acceptance/replay-task.py` 及typed-sql-task.py是本次可審計orchestration，不放長期unit。raw匯入只呼叫既有研1CLI；typed SQL只session temp，原dbo view/業務規則不改。
- 根據root要求layout test改required subset＋discovery逐一help，不硬編entrypoint數量，避免三worktree合併漂移。

分段root已審pure、reader/source、獨立setup、分類overlay、DDL/SQL、exact replay/typed runner；現在結果為ROOT_PASS_PARTIAL，不把早期pure審查等同完整slice結案。最新Python全suite320PASS（含75研2案），CLI fresh net10 Rebuild 0warning/error；33typed SQL/client與真raw JSON/雙輪/rollback-retry/112全78數值已完成且root獨立複核。具體限制及receipts見research-2-acceptance.md。

C# runtime/七stage/provider/shared查詢未變，研2無新Roslyn binding；未為本slice重新做Roslyn scan，原研1七bindings/0diagnostic屬歷史基線，不冒称最新研2freshscan。Root已補本slice完整新CLI.NET regression：Unit1269/Functional221/Integration61/Analyzer9/Architecture37，共1597PASS、1formal-reference SKIP、0fail，runner exit0。SQL環境未設定，不連正式DB；既有nullable/xUnit warnings仍在，不能說全suite0warning（先前freshCLI build0warning是不同證據）。Event20fbbd47-a73d-44ef-a412-2685f79099d8，路徑 `/tmp/research-2-root-dotnet-regression-20261003/events/root/2026-10-03/events.jsonl`。最終migration-batch-closeout的scope/stage/hooks/整體第二review/commit尚未執行，不能稱所有SOP gates完成。
