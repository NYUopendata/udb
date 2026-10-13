# 教19 Gate 2 Behavior RED v2

狀態：**v2 真實 assertion RED 證據已收集，待主 agent 審查；仍禁止 fill。** [v1 紀錄](gate2-red-record.md)及其原始 log／TRX 原樣保留為歷史，v1 沒有驗完整原始列、正向來源期望值取自受驗 boundary 常數、也沒有驗現行鍵四職級不完整組。本 v2 補齊三處，未回填 v1 完整性聲明。來源、mapping、共用 Python 前處理與獨立原件對帳沿用 v1 已核對產物；本次只修正教19契約、boundary stub 與測試。

## v2 契約覆蓋

- `TeacherBasicTeachHoursIssue` 新增 `OriginalCells`，保留 MOE 八欄或 TVEDB 十欄完整有序原列。`T19_RED_12` 現有兩個實例，分別對完整原列每個唯一字面執行斷言；契約明定 CSV 的 `original_cells_json` 欄，不接受只輸出錯誤欄或列號。
- `T19_RED_01` 的正向原件 SHA、config ID、工作表、表頭、起始列及筆數改由測試自身的核定字面給定，不引用 boundary 待驗常數；`T19_RED_02` 的負向基準也改用獨立字面。
- `T19_RED_05` 的 MOE `1085` 合成案例使用核定原件實際的 `113/2`；`T19_RED_10B` 驗四職級現行鍵既存僅有三筆時整批拒絕，不以單列同值掩蓋缺組。

## 同一來源快照的 v2 RED

[v2 source snapshot](evidence/gate2-red-v2-source-snapshot.json)含鎖定契約、兩份 mapping、CLI boundary、公開命令、Program dispatch、測試檔 SHA-256；build、discovery、test 後逐檔雜湊均與快照相同。骨架仍只回傳 `false`、空列、`pending`、空問題清單或命令 exit 2，未填教19功能。

| 證據 | 真實結果 |
| --- | --- |
| `evidence/gate2-red-v2-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` process exit **0**；51 warning、0 compiler error |
| `evidence/gate2-red-v2-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` process exit **0**；列出預期 **34** 案 |
| `evidence/gate2-red-v2-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` process exit **1**；完整 stdout／stderr 均保存 |
| `evidence/teacher19-gate2-red-v2.trx` | **34 執行、34 assertion failure、0 pass／skip／abort／error**；SHA-256 `6f8ed01292a32b37f2799c84004a16222cffba140ff9c3528c8e72143e33d111` |

[逐案 reviewer 候選摘要](evidence/gate2-red-v2-review-candidate.json)列全部 test ID、outcome 和原始錯誤首行，34 案皆為預期契約行為未成立的 xUnit assertion；無編譯、相依、discovery、testhost 或環境失敗。此結果只構成待主 agent 審查的 RED，不等同 Gate 3 GREEN、CLI 實作或任何資料寫入。
