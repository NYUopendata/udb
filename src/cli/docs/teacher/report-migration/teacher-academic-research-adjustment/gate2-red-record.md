# 教17 Gate 2 前處理與 Behavior RED

狀態：**Gate 2 執行證據已收集，待主 agent 審核；禁止 fill**。依[鎖定契約](contract-candidate.md)及[Expected Graph](expected-graph.md)建立可編譯骨架與預期行為測試。骨架只回傳 `false`、空集合、`pending`、空 CSV 或 usage exit；尚未填充教17匯入行為，亦未以 `NotImplementedException` 冒充 RED。本關正式資料庫零寫入。

## 共用 Python 前處理

核定 11410 人事室獨立平面檔經[JSON mapping](normalization-moe.json)與共用 `src/cli/tools/excel/normalize_excel.py` 產出新的平面 Excel、轉換報告及 manifest，程序 exit **0**。[精確命令與原始 log](evidence/gate2-normalize.command.json)保存在 `gate2-normalize.{stdout.txt,stderr.txt,exit}`。平面產物只留本機 `/tmp/udb-teacher17-gate2/moe/`，版本與摘要證據見[manifest](evidence/normalization-moe.manifest.json)、[轉換報告](evidence/normalization-moe.validation-report.json)。

| 項目 | SHA-256 |
| --- | --- |
| 唯讀原件 | `797f3eb2b172044d58103fb6ddaaaed8e54e3eb69b67fef5ecf22c80b9ef0149` |
| mapping | `190f9bee7cd09635b3182f0676918c22d0f2ab6660ad22a0126adfe5037e732d` |
| 正規化平面 XLSX | `57cbcc5ce3a24919e343d61c73db4c445b66647c42413257932f0919ba41e565` |
| 轉換報告 | `f155179965907adf792277c338d6aa6bf386cd552ce28fadaf6695468aa327df` |

Manifest 記來源第 2–201 列與平面第 2–201 列一一對應，共 200 列、九欄；`allowedDataRowTransforms=[]`、`appliedDataRowTransforms=[]`。報告 `success=true`、七項檢查全過、無隔離列。[獨立原件核對程式](oracle/verify_gate2_original.py)不讀 mapping 或正規化程式，直接比較原件與平面，核對 **200×9＝1,800 個資料格**、九個表頭格、原列與三個產物雜湊，零差；數字格以文字值比較。[機器摘要與命令](evidence/gate2-original-parity.json)及 `gate2-original-parity.{command.json,stderr.txt,exit}` 已保存。本關尚未驗 CLI JSON 或 SQL。

## 同一來源快照的 Behavior RED

新增教17 contract boundary 與 CLI 命令骨架，Program 僅加教17 dispatch；新測試檔 `TeacherAcademicResearchAdjustmentContractTests.cs` 覆蓋以下 33 個 theory/Fact 案例：

| 測試 ID | 契約行為 |
| --- | --- |
| `T17_RED_01`、`02`（4 案） | 核定原件、工作表、表頭、列數契約與拒絕 |
| `T17_RED_03`、`04`（4 案） | manifest／報告／mapping／產物 SHA 及原列追溯 |
| `T17_RED_05`（3 案）、`06`（2 案） | 113 下、114 上期間；`部分完成→partially_finished`；未核定期間拒絕 |
| `T17_RED_07`（7 案） | 公告擴充「是」、空白、三欄矛盾、未核定舊狀態逐欄拒絕 |
| `T17_RED_08`、`09`、`10` | 來源重鍵、缺校參照、缺期間參照 |
| `T17_RED_11`、`12`（3 案）、`13`、`14` | 同值忽略保留 Y、任一欄異值拒絕、缺列新增、舊鍵衝突 |
| `T17_RED_15`、`16` | 七欄問題 CSV 與跳脫；CLI 只接受 normalized 輸入並輸出問題清單 |

[來源快照](evidence/gate2-red-source-snapshot.json)列四個程式／測試檔 SHA-256；build、discovery、test 後重算皆相同。[逐案 reviewer 候選摘要](evidence/gate2-red-review-candidate.json)列所有 test ID、結果與錯誤首行。

| 證據 | 實際結果 |
| --- | --- |
| `evidence/gate2-red-build.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet build` process exit **0**；**0 compiler error、51 warning** |
| `evidence/gate2-red-discovery.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test --list-tests` process exit **0**；列出全部 **33** 案 |
| `evidence/gate2-red-test.{command.json,stdout.txt,stderr.txt,exit}` | `dotnet test` process exit **1**；完整 stdout／stderr，無測試主機、相依或環境錯誤 |
| 本機 `evidence/teacher17-gate2-red.trx` | **33 執行、33 assertion failure、0 pass／skip／abort／error**；SHA-256 `61741539fa1082e212d0d63a3b34db0ef1185462ae4f334bcb65ff23f1f5ddc5` |

33 個錯誤首行皆為 `Assert.Throws`、`Assert.Equal`、`Assert.Single`、`Assert.True` 或 `Assert.StartsWith`。失敗直接對應骨架尚未實作的契約行為；沒有把 build、discovery 或環境錯誤當作 RED。TRX 留本機且受本目錄 `.gitignore` 忽略。主 agent 明確審查放行前不進 Gate 3 fill。
