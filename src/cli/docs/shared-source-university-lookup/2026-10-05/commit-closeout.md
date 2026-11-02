# 共用來源學校查詢提交收尾

狀態：`INCLUDED_IN_THIS_COMMIT`。使用者已授權commit；root執行最終提交，未授權push。基底 `b9dafcb5ef37073bf9178592bef478f68e3e2e4e`。

## 獨立提交快照

從選擇性staged tree `e806dc9042d54b759cf16f20eebdf24b21316b25` 執行git archive至 `/tmp/source-lookup-staged-ub8AQg`，git init僅提供root locator；不含研2／研3／AcademicExchange dirty。後續只有收尾文件更動，runtime／測試／oracle與已驗快照相同。

- 完整CLI solution build成功；skill結果 `/tmp/source-lookup-staged-build.log`，原始log `/tmp/build-log-4s0fu3nr.json`，diagnostics `/tmp/build-diagnostics-u0ccrj14.json`。108筆nullable warning診斷（含工具重複收集），沒有error；既有警告未隱藏。
- 完整.NET **1681 PASS／0SKIP**：unit1269、functional221、integration62、analyzer9、architecture37、研4 38、研5 45。`/tmp/source-lookup-staged-dotnet.log`。
- 完整Python **285 PASS**：`/tmp/source-lookup-staged-python-retry.log`。
- 與dirty工作目錄1727／360的差異，是未納入AcademicExchange46與研2 Python75，不是刪除本批測試。
- SQL測試只明示 `IPWEB_SOURCE_UNIVERSITY_TEST_CONNECTION` 指向 `127.0.0.1,14356 / IPWEB_SOURCE_LOOKUP_20261005`；移除原historical connection環境變數。交易fixture rollback，不reset資料庫。

Python第一次collect失敗：Agent venv未提供openpyxl，9項collection error；保留 `/tmp/source-lookup-staged-python.log`。使用既有 `/home/cys/.local/lib/python3.10/site-packages` 與系統第三方依賴PYTHONPATH重跑成功，沒有注入任何repo工具目錄／修改產品碼。測試skill程序exit0不能單獨當PASS，已核對其事件FAILED與實際pytest輸出再重跑。

## 範圍、hook與審查

index起始為空。只stage本批query、contract、test、oracle和新收尾文件。共享Program／slnx／研2紀錄／test_tools_layout均保持未stage；HEAD現有tools-layout已含研4／研5兩入口且24入口斷言在快照通過，無需混入dirty研2差異。

`git diff --cached --check`通過。`core.hooksPath`未設定，實際 `/home/cys/core/projects/udb/.git/hooks/pre-commit` 不存在，無可執行pre-commit hook；未聲稱hook已執行。

root已審讀runtime SQL、3.0 contract、隔離integration、學生／會計oracle，未見阻擋提交finding；本批刻意與Legacy差異和第二agent review要求位於 `plan/reviews/migration-batch-closeout/2026-10-05-shared-source-university-lookup-*`。

保留限制：正式schema／今日reference未驗，全報表Excel未重播，10/2 snapshot僅歷史觀察。不得將本批lookup fixture通過提升為所有報表正式驗收。
