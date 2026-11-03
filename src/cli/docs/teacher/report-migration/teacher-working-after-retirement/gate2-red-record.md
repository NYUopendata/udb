# 教14 Gate 2 前處理與 Behavior RED

狀態：共用 Python 前處理及獨立原件預核通過；**V2 Behavior RED 候選，待主 agent 審查**。V1 曾由主 agent 審查，但新增五案後 source snapshot 已變，須以 V2 放行後才能填充。C# 是可編譯的固定回傳 stub，尚未填充匯入行為。核定規則見[契約](contract-candidate.md)，預期依賴見[Expected Graph](expected-graph.md)。

## 共用 Python 與獨立來源對帳

核定 114 平面原件及 [mapping](normalization-moe.json) 經 `src/cli/tools/excel/normalize_excel.py` 執行，實際 process exit 0；確切命令、完整 stdout／stderr 及 exit 存於 `evidence/gate2-normalize.*`。產物留於本機 `/tmp/udb-teacher14-gate2/moe/`，manifest 與報告另存 [evidence/normalization-moe.manifest.json](evidence/normalization-moe.manifest.json)、[evidence/normalization-moe.validation-report.json](evidence/normalization-moe.validation-report.json)。原件 SHA `bc5b6389e6fdc025fc1ae8ad8b37d70a80593b6a71d1e305ad94f1a7319903bb`；mapping SHA `93f2a2eeeb56d8f71ac7c457b30118d772493b9eb2558d5d0ed76b0d956d0a7f`；平面產物 SHA `cb3fd3c73e93ebf997e0ca106de39f71e7ad642791fd05f07cdc9d0de9f3d166`；報告 SHA `e95c81c3469f6c670cbdf1acb84462582c65f47a9e6beb1e3fb024c1bd77e192`。manifest 記 100 列、原件 2–101 → 平面 2–101，無隔離列，報告 `success=true` 且 7 項檢查全過。

[獨立原件 oracle](oracle/verify_gate2_original.py)直接讀核定 Excel，不重用共用 Python 或 mapping；比對 100×9＝**900 個資料格零差**、表頭 9 格、原列映射、四種 SHA 及報告。原件的數字型儲存格在平面產物呈十進位字串，oracle 對數字作十進位文字比較；文字原值逐字比較。[機器摘要](evidence/gate2-original-parity.json)記錄這個表示差異。這是前處理預核，尚非 CLI JSON 或 SQL 驗收。

## V1 RED 歷史

依 [Expected Graph](expected-graph.md) 建立 `TeacherWorkingAfterRetirementContractBoundary`、來源／目標 DTO、驗證例外及命令 stub，`Program` 有教14 dispatch。stub 使用固定 `false`、空集合、`pending`、空 JSON 或 usage 回傳，無 `NotImplementedException`。兩個測試檔涵蓋來源契約、manifest 四種 SHA 與原列映射、三職位與零值、小計及計數錯誤、參照、來源重鍵、同值／異值既存分類、issue 原列，以及 CLI 的 normalized 輸入與 raw／缺 artifact 拒絕。

| 證據 | 實際結果 |
| --- | --- |
| `evidence/gate2-red-source-snapshot.json` | `Program`、stub、測試共 6 個來源檔 SHA；build、discovery、test 後均未變 |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` process exit **0**，0 compiler error；51 個既有 warning |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` process exit **0**，列出全部 **22** 個教14案例 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` process exit **1**；完整 stdout／stderr，無 testhost 或 discovery 失敗 |
| `evidence/teacher14-gate2-red.trx` | **22 執行、22 assertion failure、0 pass／skip／abort／error**；SHA-256 `be25c84c369284c1b34020c9fa0c614a0705119733bfbf12fed52c3861e4c567` |

[V1 reviewer 摘要](evidence/gate2-red-review-candidate.json)列出逐 test ID、失敗 assertion、命令、exit、source SHA 與 TRX SHA。22 案皆因固定 stub 尚未實作契約行為而失敗，失敗類型只有 `Assert.True`、`Assert.Equal`、`Assert.Throws`、`Assert.Contains`。V1 TRX 依本表冊 `evidence/.gitignore` 的 `*.trx` 留在本機供審，不納入 commit；完整 log 與機器摘要可交付。

## V2 補強與 RED

V1 主審訊息到達前，已補五個拒絕案例：公告「職員」錯表頭、manifest 中來源／mapping／產物／報告四種 SHA 各自異值。只有 `TeacherWorkingAfterRetirementContractTests.cs` 的 source SHA 改變，其餘五個 stub／test／Program 檔與 V1 同值；V1 紀錄保留，不回填為 V2。詳 [V2 reviewer 候選摘要](evidence/gate2-red-v2-review-candidate.json) 的 `v1_to_v2_changed_files` 與新增案例。

V2 同一份 [source snapshot](evidence/gate2-red-v2-source-snapshot.json) 的 build process exit **0**、0 compiler error；discovery exit **0** 並列出 **27** 案；test process exit **1**。TRX 顯示 **27 執行、27 assertion failure、0 pass／skip／abort／error**，失敗類型仍只有 `Assert.True`、`Assert.Equal`、`Assert.Throws`、`Assert.Contains`，沒有 testhost、依賴或環境失敗。確切命令、完整 stdout／stderr 及 process exit 留於 `evidence/gate2-red-v2-{build,discovery,test}.*`。本機 `evidence/teacher14-gate2-red-v2.trx` 的 SHA-256 為 `53bbe6f29f7eed8da9f089fe7dfa23faa12fe5978fa6dc4b791f633f0998d331`，依局部 ignore 不入 commit。

Gate 2 V2 尚待主 agent reviewer 放行，**未開始填充 CLI 實作**。Gate 3 實作與 Gate 4 隔離 SQL 驗收均未開始；正式庫僅 SELECT，寫入 0。
